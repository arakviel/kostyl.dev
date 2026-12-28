// Спільне для роликів лекції «Grafana Loki та Alloy».
export { file, lines, unspot, terminal, newTerminal, quiet, GRAFANA, login, explore } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PS } from './monitoring-04-common.mjs';
export { warm } from './monitoring-05-common.mjs';
export { tallEditor } from './monitoring-07-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/loki-demo';
export const open = (s) => openFolder(s, FOLDER);
