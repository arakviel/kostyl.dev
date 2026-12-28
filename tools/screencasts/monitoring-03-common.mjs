// Спільне для роликів лекції «Метрики в .NET».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
import { open as openFolder, terminal, newTerminal } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/metrics-demo';
export const open = (s) => openFolder(s, FOLDER);
export const COUNTERS = 'dotnet dotnet-counters monitor --name Shop --counters';

// зупиняє магазин і навантаження, які лишилися від попереднього ролика
export const FREE_PORT = "pkill -f 'runfile/load[-]'; kill $(/usr/sbin/lsof -tiTCP:5100 -sTCP:LISTEN) 2>/dev/null; sleep 2";

/** Чистий термінал із уже запущеним магазином; усе це лишається за кадром. */
export async function shop(s, flags = '') {
  await newTerminal(s);
  await terminal(s, FREE_PORT, 2500);
  await terminal(s, `(dotnet run --project Shop ${flags} >/dev/null 2>&1 &)`, 8000);
  await terminal(s, 'clear', 500);
}

/** Вихід з dotnet-counters. */
export async function quit(s) {
  await s.page.keyboard.press('q');
  await s.wait(1500);
}
