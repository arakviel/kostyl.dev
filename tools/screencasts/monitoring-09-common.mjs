// Спільне для роликів лекції «Структуровані логи з Serilog».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { warm } from './monitoring-05-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/serilog-demo';
export const open = (s) => openFolder(s, FOLDER);
export const LOGS = 'docker compose logs api --no-log-prefix';
