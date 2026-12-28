// Спільне для роликів лекції «Сповіщення Grafana».
export { file, lines, unspot, terminal, newTerminal, quiet, GRAFANA, login } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/alerts-demo';
export const open = (s) => openFolder(s, FOLDER);
