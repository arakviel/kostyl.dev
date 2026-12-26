// What a person has to look at, plus what a machine can tell: build/check.jpg, loudness, length, traces.
import { execFileSync, spawnSync } from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';

const project = process.argv[2];
const id = path.basename(project);
const file = `${project}/out/${id}.mp4`;
const srt = fs.readFileSync(`${project}/out/${id}.srt`, 'utf8');
const seconds = [...srt.matchAll(/(\d\d):(\d\d):(\d\d),(\d+) -->/g)].map((m) => +m[1] * 3600 + +m[2] * 60 + +m[3] + 1);
const picks = seconds.filter((_, i) => i % Math.max(1, Math.ceil(seconds.length / 12)) === 0);

const frames = picks.map((at, i) => {
  const frame = `${project}/build/check-${String(i).padStart(2, '0')}.jpg`;
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-ss', String(at), '-i', file, '-frames:v', '1', '-vf', 'scale=640:360', frame]);
  return frame;
});
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-pattern_type', 'glob', '-i', `${project}/build/check-*.jpg`,
  '-vf', `tile=3x${Math.ceil(frames.length / 3)}:padding=6:color=red`, '-frames:v', '1', `${project}/build/check.jpg`]);
frames.forEach((frame) => fs.rmSync(frame));

const length = execFileSync('ffprobe', ['-v', 'error', '-show_entries', 'format=duration', '-of', 'csv=p=0', file]).toString().trim();
const loud = spawnSync('ffmpeg', ['-hide_banner', '-i', file, '-af', 'ebur128=peak=true', '-vn', '-f', 'null', '-']).stderr.toString();
const summary = loud.slice(loud.lastIndexOf('Summary:'));
console.log(`length ${Number(length).toFixed(1)} s, loudness ${/I:\s+(-?[\d.]+)/.exec(summary)?.[1]} LUFS, peak ${/Peak:\s+(-?[\d.]+)/.exec(summary)?.[1]} dBFS`);
console.log('frames to look at: build/check.jpg');
