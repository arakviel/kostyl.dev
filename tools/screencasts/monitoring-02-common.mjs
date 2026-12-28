// Спільне для роликів лекції «Health Checks». Дії з редактором і терміналом ті самі, що в першій лекції.
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/health-demo';
export const open = (s) => openFolder(s, FOLDER);
export const HEALTH = "curl -s -w '  %{http_code}\\n' localhost:5090/health";
export const PS = 'docker compose ps --format "table {{.Service}}\\t{{.Status}}"';

export const inside = (copy, path) => `docker compose exec ${copy} curl -s -w '  %{http_code}\\n' localhost:8080${path}`;

/** Очищає термінал і виконує команду. */
export async function run(s, command, wait = 1500) {
  await s.page.keyboard.type('clear', { delay: 20 });
  await s.page.keyboard.press('Enter');
  await s.wait(300);
  await s.page.keyboard.type(command, { delay: 35 });
  await s.wait(400);
  await s.page.keyboard.press('Enter');
  await s.wait(wait);
}
