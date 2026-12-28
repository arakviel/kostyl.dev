// Спільне для роликів лекції «Весь стек моніторингу».
export { file, lines, unspot, terminal, newTerminal, quiet, GRAFANA } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { tallEditor } from './monitoring-07-common.mjs';
export { explore } from './monitoring-12-common.mjs';
import { open as openFolder, GRAFANA } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/lgtm-demo';
export const open = (s) => openFolder(s, FOLDER);

export async function login(page) {
  await page.goto(`${GRAFANA}/login`);
  await page.locator('input[name="user"]').fill('admin');
  await page.locator('input[name="password"]').fill('demo-grafana-pass'); // з локального .env демо
  await page.getByTestId('data-testid Login button').click();
  await page.waitForURL((url) => !url.pathname.includes('/login'));
  await page.waitForTimeout(2000);
}
