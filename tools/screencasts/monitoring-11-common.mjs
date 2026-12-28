// Спільне для роликів лекції «Розподілене трасування з OpenTelemetry».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PS } from './monitoring-04-common.mjs';
export { warm } from './monitoring-05-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/tracing-demo';
export const open = (s) => openFolder(s, FOLDER);
export const DASHBOARD = 'http://localhost:18888';
