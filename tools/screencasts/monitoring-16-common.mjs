// Спільне для роликів лекції «Навантажувальне тестування з k6».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/k6-demo';
export const open = (s) => openFolder(s, FOLDER);
