// Спільне для роликів лекції «Prometheus: вступ».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/prometheus-demo';
export const PROM = 'http://localhost:9090';
export const open = (s) => openFolder(s, FOLDER);
export const PS = 'docker compose ps --format "table {{.Service}}\\t{{.Status}}"';
export const query = (expr, tab = 'table', extra = '') =>
  `${PROM}/query?g0.expr=${encodeURIComponent(expr)}&g0.tab=${tab}${extra}`;

/** Сторінка Prometheus дрібна для відео: збільшуємо. */
export async function zoomed(page, url, zoom = 1.3, wait = 2500) {
  await page.goto(url);
  await page.waitForTimeout(wait);
  await page.evaluate((value) => { document.body.style.zoom = String(value); }, zoom);
}
