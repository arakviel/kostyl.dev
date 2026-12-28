// Спільне для роликів лекції «PromQL».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PROM, query, zoomed, PS } from './monitoring-04-common.mjs';
export { warm } from './monitoring-05-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';
import { query, zoomed } from './monitoring-04-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/promql-demo';
export const open = (s) => openFolder(s, FOLDER);

export const REQUESTS = 'http_server_request_duration_seconds_count';
export const table = (page, expr, zoom = 1.2) => zoomed(page, query(expr), zoom);
export const graph = (page, expr, zoom = 1) => zoomed(page, query(expr, 'graph', '&g0.range_input=5m'), zoom, 3000);
