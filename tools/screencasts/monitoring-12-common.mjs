// Спільне для роликів лекції «Grafana Tempo».
export { file, lines, unspot, terminal, newTerminal, quiet, GRAFANA, login } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PS } from './monitoring-04-common.mjs';
export { warm } from './monitoring-05-common.mjs';
export { tallEditor } from './monitoring-07-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';
import { GRAFANA } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/tempo-demo';
export const open = (s) => openFolder(s, FOLDER);

export const explore = (uid, type, query) =>
  `${GRAFANA}/explore?schemaVersion=1&orgId=1&panes=${encodeURIComponent(JSON.stringify({
    a: { datasource: uid, range: { from: 'now-15m', to: 'now' }, queries: [{ refId: 'A', datasource: { uid, type }, ...query }] },
  }))}`;

/** Замінює весь текст запиту в редакторі й запускає його. */
export async function query(s, page, text) {
  await s.click(page.locator('.monaco-editor').first());
  await page.keyboard.press('Control+A');
  await page.keyboard.press('Backspace');
  await page.keyboard.insertText(text);
  await s.wait(800);
  await page.keyboard.press('Shift+Enter');
  await s.wait(3000);
}
