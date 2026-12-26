// Plays a scenario on a virtual screen and captures that screen; every line of speech gets its time mark.
import { spawn } from 'node:child_process';
import fs from 'node:fs';
import { chromium } from '/deps/node_modules/playwright/index.mjs';
import { serve } from './server.mjs';
import { overlay, overlayColors, sleep, Stage } from './stage.mjs';

const project = process.argv[2];
const dry = process.argv.includes('--dry');
const scenario = (await import(`${project}/scenario.mjs`)).default;
const build = `${project}/build`;
if (scenario.mode === 'cut') throw new Error("a 'cut' scenario has its own recording: run `build`");
const narration = dry
  ? scenario.steps.map(() => ({ duration: 0.3 }))
  : JSON.parse(fs.readFileSync(`${build}/narration.json`, 'utf8'));
if (narration.length !== scenario.steps.length) throw new Error('narration.json is out of date: run `voice` again');

await serve();
// an app on the host answers as http://localhost:<port>, which browsers treat as secure
const forwards = (scenario.forward ?? []).map((port) =>
  spawn('socat', [`TCP-LISTEN:${port},fork,reuseaddr`, `TCP:host.docker.internal:${port}`], { stdio: 'ignore' }),
);
const screen = spawn('Xvfb', [':99', '-screen', '0', '1920x960x24', '-nolisten', 'tcp'], { stdio: 'ignore' });
await sleep(800);

// the language of the browser is the language of the app shown in it (VS Code must get en-US)
const locale = scenario.locale ?? 'uk-UA';
const languages = `${locale},${locale.slice(0, 2)}`;
// no password bubbles, leak warnings or offers to translate over the picture
const profile = fs.mkdtempSync('/tmp/profile-');
fs.mkdirSync(`${profile}/Default`);
fs.writeFileSync(
  `${profile}/Default/Preferences`,
  JSON.stringify({
    credentials_enable_service: false,
    profile: { password_manager_enabled: false, password_manager_leak_detection: false },
    translate: { enabled: false },
    intl: { accept_languages: languages, selected_languages: languages },
  }),
);
const context = await chromium.launchPersistentContext(profile, {
  headless: false,
  viewport: null,
  locale,
  env: { ...process.env, DISPLAY: ':99', LANGUAGE: locale.slice(0, 2) },
  args: ['--kiosk', '--force-device-scale-factor=1.3333333', '--window-position=0,0', '--window-size=1440,720',
    `--lang=${locale}`, '--disable-features=Translate,TranslateUI'],
  ignoreDefaultArgs: ['--enable-automation'],
});
await context.addInitScript(overlay, overlayColors);
const page = context.pages()[0] ?? (await context.newPage());
page.setDefaultTimeout(scenario.timeout ?? 10000);
const stage = new Stage(page);
// off camera: open the application, log in, load the editor; `build` lays the title card over the `title` step
await scenario.setup?.(stage, page);
await page.evaluate(() => document.fonts.ready);
await sleep(600);
stage.clicks.length = 0;

const capture = spawn('ffmpeg', [
  '-y', '-f', 'x11grab', '-draw_mouse', '0', '-framerate', '30', '-video_size', '1920x960', '-i', ':99',
  '-c:v', 'libx264', '-preset', 'ultrafast', '-qp', '0', '-pix_fmt', 'yuv444p', `${build}/capture.mkv`,
]);
let log = '';
const startedAt = await new Promise((resolve, reject) => {
  capture.stderr.on('data', (chunk) => {
    log += chunk;
    const found = /start: (\d+\.\d+)/.exec(log);
    if (found) resolve(Number(found[1]) * 1000);
  });
  capture.on('exit', () => reject(new Error(log)));
});

const offsets = [];
let failure;
try {
  await sleep(500);
  for (const [index, step] of scenario.steps.entries()) {
    stage.lineStart = Date.now();
    stage.lineLength = narration[index].duration * 1000;
    offsets.push((stage.lineStart - startedAt) / 1000);
    await step.run?.(stage, page);
    await stage.at(1);
    await sleep(dry ? 100 : (step.pause ?? 600));
    if (dry) await page.screenshot({ path: `${build}/dry-${String(index).padStart(2, '0')}.jpg`, type: 'jpeg', quality: 60 });
    console.log('step', index, 'ok');
  }
  await sleep(900);
} catch (error) {
  failure = error;
  await page.screenshot({ path: `${build}/failure.png` });
}

capture.removeAllListeners('exit');
capture.stdin.write('q');
await new Promise((resolve) => capture.on('exit', resolve));
await context.close();
screen.kill();
forwards.forEach((child) => child.kill());
if (failure) {
  console.error(failure);
  process.exit(1);
}
fs.writeFileSync(`${build}/timeline.json`, JSON.stringify({ offsets, clicks: stage.clicks.map((t) => (t - startedAt) / 1000) }));
console.log('dropped frames', [...log.matchAll(/drop=\s*(\d+)/g)].at(-1)?.[1] ?? 0);
process.exit(0);
