// kostyl.dev look: the tokens of the college-videos skill, the title card and the watermark (in the subtitle band).
import fs from 'node:fs';

export const COLOR = { ground: '#0A0B17', panel: '#0F1120', ink: '#EDEFF7', muted: '#8B90B0', gold: '#F2B230' };

export const logo = () => fs.readFileSync('/repo/public/logo-wordmark-dark.svg', 'utf8').replace('<svg ', '<svg class="logo" ');

/** Sizes are in CSS px at a 1440×720 viewport, which the video shows 1.333 times larger. */
export const titleCard = ({ title, subtitle = '', module = '' }) => `<!doctype html>
<meta charset="utf-8">
<style>
  body { margin: 0; width: 100vw; height: 100vh; overflow: hidden; color: ${COLOR.ink}; font-family: Outfit, sans-serif;
    background: radial-gradient(60% 55% at 50% 0%, rgb(242 178 48 / .12), transparent 70%),
      radial-gradient(45% 55% at 100% 100%, rgb(255 77 109 / .17), transparent 70%),
      radial-gradient(45% 55% at 0% 100%, rgb(79 90 147 / .2), transparent 70%), ${COLOR.ground} }
  main { position: absolute; left: 96px; right: 96px; top: 50%; transform: translateY(-50%) }
  .module { display: inline-block; padding: 6px 16px; border-radius: 8px; background: ${COLOR.gold}; color: ${COLOR.ground};
    font-size: 24px; font-weight: 700 }
  h1 { margin: 28px 0 16px; max-width: 1000px; font-size: 56px; line-height: 1.12; font-weight: 700 }
  p { margin: 0; font-size: 28px; color: ${COLOR.muted} }
</style>
<main>${module ? `<span class="module">${module}</span>` : ''}<h1>${title}</h1><p>${subtitle}</p></main>`;
