// Picture + speech + clicks + subtitles -> out/<id>.mp4, .srt and a poster.
import { execFileSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';
import { chromium } from '/deps/node_modules/playwright/index.mjs';
import { COLOR, logo, titleCard } from './brand.mjs';

const project = process.argv[2];
const id = path.basename(project);
const build = `${project}/build`;
const scenario = (await import(`${project}/scenario.mjs`)).default;
const narration = JSON.parse(fs.readFileSync(`${build}/narration.json`, 'utf8'));
if (narration.length !== scenario.steps.length) throw new Error('narration.json is out of date: run `voice` again');

const ffmpeg = (...args) => execFileSync('ffmpeg', ['-y', '-loglevel', 'error', ...args], { stdio: 'inherit' });
const probe = (file) => Number(execFileSync('ffprobe', ['-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', file]));
const clean = ['-map_metadata', '-1', '-fflags', '+bitexact', '-flags:v', '+bitexact', '-flags:a', '+bitexact'];
const lossless = ['-r', '30', '-c:v', 'libx264', '-preset', 'ultrafast', '-qp', '0', '-pix_fmt', 'yuv444p'];
const FIT = `scale=1920:960:force_original_aspect_ratio=decrease,pad=1920:960:(ow-iw)/2:(oh-ih)/2:color=0x${COLOR.ground.slice(1)},setsar=1`;

// the watermark and, for a cut video, the title picture are drawn by the browser
const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1440, height: 720 }, deviceScaleFactor: 4 / 3 });
await page.setContent(`<style>body{margin:0;background:transparent}.logo{display:block;width:144px;height:36px;opacity:.7}</style>${logo()}`);
await page.locator('.logo').screenshot({ path: `${build}/logo.png`, omitBackground: true });
await page.setContent(titleCard(scenario));
await page.evaluate(() => document.fonts.ready);
await page.screenshot({ path: `${build}/title.png` });
await browser.close();

/** A recording made elsewhere: every step takes its slice, stretched or held to the length of its line. */
function cut() {
  const parts = [];
  const offsets = [];
  let time = 0;
  scenario.steps.forEach((step, index) => {
    const length = Math.ceil((narration[index].duration + (step.pause ?? 0.6)) * 30) / 30;
    const part = `${build}/part-${String(index).padStart(2, '0')}.mkv`;
    if (step.title) {
      ffmpeg('-loop', '1', '-i', `${build}/title.png`, '-t', String(length), '-vf', FIT, ...lossless, part);
    } else {
      const source = path.resolve(project, step.source ?? scenario.source);
      const span = step.to - step.from;
      if (!(span > 0)) throw new Error(`step ${index}: needs from < to`);
      // too long: play faster, at most 2.5×, then cut the tail; too short: hold the last frame
      const speed = Math.min(Math.max(span / length, 1), 2.5);
      ffmpeg('-ss', String(step.from), '-t', String(span), '-i', source, '-an', '-vf',
        `setpts=PTS/${speed},fps=30,${FIT},tpad=stop_mode=clone:stop_duration=${length}`, '-t', String(length), ...lossless, part);
    }
    parts.push(part);
    offsets.push(time);
    time += probe(part);
  });
  fs.writeFileSync(`${build}/parts.txt`, parts.map((p) => `file '${p}'`).join('\n'));
  ffmpeg('-f', 'concat', '-safe', '0', '-i', `${build}/parts.txt`, '-c', 'copy', `${build}/capture.mkv`);
  return { offsets, clicks: [] };
}

const { offsets, clicks = [] } = scenario.mode === 'cut' ? cut() : JSON.parse(fs.readFileSync(`${build}/timeline.json`, 'utf8'));
const length = probe(`${build}/capture.mkv`);

const LIMIT = 70;

/** A long line becomes several captions, cut at sentence and clause ends where possible. */
function captions(text) {
  const parts = text.match(/[^.!?,:;—]+[.!?,:;—»]*\s*/g) ?? [text];
  const result = [];
  let current = '';
  for (const part of parts.flatMap((p) => (p.length > LIMIT ? p.match(new RegExp(`.{1,${LIMIT}}(\\s|$)`, 'g')) : [p]))) {
    if (current && (current + part).trim().length > LIMIT) {
      result.push(current.trim());
      current = '';
    }
    current += part;
  }
  if (current.trim()) result.push(current.trim());
  return result;
}

/** When the speaker has said this share of the line's letters. */
function timeAt(share, { words, duration }) {
  const total = words.reduce((sum, w) => sum + w.word.trim().length, 0);
  let seen = 0;
  for (const word of words) {
    seen += word.word.trim().length;
    if (seen / total >= share) return word.end;
  }
  return duration * share;
}

const cues = [];
scenario.steps.forEach((step, index) => {
  const spoken = narration[index];
  const chunks = captions(step.say);
  const all = chunks.join('').length;
  let letters = 0;
  let from = 0;
  chunks.forEach((chunk, n) => {
    letters += chunk.length;
    const to = n === chunks.length - 1 ? spoken.duration + 0.25 : timeAt(letters / all, spoken);
    cues.push({ from: offsets[index] + from, to: offsets[index] + to, text: chunk });
    from = to;
  });
});

const stamp = (seconds, comma) => {
  const ms = Math.round(seconds * 1000);
  const pad = (n, size = 2) => String(n).padStart(size, '0');
  const head = `${pad(Math.floor(ms / 3600000))}:${pad(Math.floor(ms / 60000) % 60)}:${pad(Math.floor(ms / 1000) % 60)}`;
  return comma ? `${head},${pad(ms % 1000, 3)}` : `${head.slice(1)}.${pad(Math.floor((ms % 1000) / 10))}`;
};
const bgr = (hex) => `&H00${hex.slice(5, 7)}${hex.slice(3, 5)}${hex.slice(1, 3)}`;

fs.writeFileSync(`${project}/out/${id}.srt`, cues.map((c, i) => `${i + 1}\n${stamp(c.from, true)} --> ${stamp(c.to, true)}\n${c.text}\n`).join('\n'));
fs.writeFileSync(
  `${build}/subtitles.ass`,
  `[Script Info]
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080

[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: Line,Outfit,46,${bgr(COLOR.ink)},${bgr(COLOR.ink)},&H00000000,&H00000000,0,0,0,0,100,100,0,0,1,0,0,5,80,80,0,1

[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
${cues.map((c) => `Dialogue: 0,${stamp(c.from)},${stamp(c.to)},Line,,0,0,0,,{\\pos(880,1020)}${c.text}`).join('\n')}
`,
);

// sound first: every line at its mark, a soft click at every press, as long as the picture
const click = `${build}/click.wav`;
const sounds = [
  ...narration.map((line, i) => ({ file: `${build}/${line.file}`, at: offsets[i], volume: 1 })),
  ...(fs.existsSync(click) ? clicks.map((at) => ({ file: click, at, volume: 0.3 })) : []),
];
const chains = sounds.map((s, i) => `[${i}:a]aresample=48000,volume=${s.volume},adelay=${Math.round(s.at * 1000)}:all=1[a${i}]`);
const mix = `${sounds.map((_, i) => `[a${i}]`).join('')}amix=inputs=${sounds.length}:normalize=0,apad=whole_dur=${length},loudnorm=I=-16:TP=-1.5:LRA=11,aresample=48000[voice]`;
ffmpeg(...sounds.flatMap((s) => ['-i', s.file]), '-filter_complex', `${chains.join(';')};${mix}`, '-map', '[voice]', '-t', String(length), ...clean, `${build}/voice.wav`);

// a live recording shows the application all along: the title card covers the steps marked `title`
const covered = scenario.mode === 'cut' ? [] : scenario.steps.flatMap((step, i) => (step.title ? [`between(t,${offsets[i]},${offsets[i + 1] ?? length})`] : []));
if (covered.length && scenario.steps[0].title) covered.push(`lt(t,${offsets[0]})`);
const front = covered.length ? `[0:v][3:v]overlay=0:0:enable='${covered.join('+')}'[front];[front]` : '[0:v]';
ffmpeg(
  '-i', `${build}/capture.mkv`, '-i', `${build}/voice.wav`, '-i', `${build}/logo.png`, '-i', `${build}/title.png`,
  '-filter_complex', `${front}pad=1920:1080:0:0:color=0x${COLOR.ground.slice(1)}[band];[band][2:v]overlay=1688:996[mark];[mark]ass=${build}/subtitles.ass,format=yuv420p[picture]`,
  '-map', '[picture]', '-map', '1:a', '-t', String(length),
  '-c:v', 'libx264', '-preset', 'slow', '-crf', '20', '-r', '30', '-c:a', 'aac', '-b:a', '160k', '-ac', '2',
  ...clean, '-movflags', '+faststart+use_metadata_tags', `${project}/out/${id}.mp4`,
);
ffmpeg('-ss', String(scenario.posterAt ?? 1), '-i', `${project}/out/${id}.mp4`, '-frames:v', '1', '-q:v', '3', ...clean, `${project}/out/${id}-poster.jpg`);
console.log('built', `out/${id}.mp4`);
