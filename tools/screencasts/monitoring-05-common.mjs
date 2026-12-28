// Спільне для роликів лекції «ASP.NET Core і Prometheus».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PROM, query, zoomed, PS } from './monitoring-04-common.mjs';
import { open as openFolder, file } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/aspnet-prometheus-demo';
export const open = (s) => openFolder(s, FOLDER);

/** Розширення C# вантажиться за кадром, щоб його повідомлення не потрапили в запис. */
export async function warm(s) {
  await file(s, 'Program.cs');
  await s.wait(12000);
  await s.command('Notifications: Clear All Notifications');
  await s.command('View: Close All Editors');
}
