// Спільне для роликів лекції «Grafana: перший дашборд».
export { file, lines, unspot, terminal, newTerminal, quiet, GRAFANA, login } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
export { PS } from './monitoring-04-common.mjs';
export { warm } from './monitoring-05-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/grafana-demo';
export const open = (s) => openFolder(s, FOLDER);
export const RPS = 'sum by (http_route) (rate(http_server_request_duration_seconds_count{http_route!=""}[1m]))';
export const P95 = 'histogram_quantile(0.95, sum by (le, http_route) (rate(http_server_request_duration_seconds_bucket{http_route!=""}[1m])))';

/**
 * У контейнері запису редактор запитів Grafana лишається заввишки 5 px (міряє сам себе до появи шрифту),
 * тож його обгортці задаємо повну висоту. Викликати перед переходами на сторінки Grafana.
 */
export const tallEditor = (page) =>
  page.addInitScript(() => addEventListener('DOMContentLoaded', () => {
    const style = document.createElement('style');
    style.textContent = 'div:has(> .monaco-editor) { height: 100% !important }'
      // редактор TraceQL згортається разом із усіма обгортками, тож їм потрібна ще й мінімальна висота
      + 'div:has(> .monaco-editor), div:has(> div > .monaco-editor), div:has(> div > div > .monaco-editor),'
      + '.monaco-editor, .monaco-editor .overflow-guard { min-height: 34px !important }';
    document.head.append(style);
  }));
