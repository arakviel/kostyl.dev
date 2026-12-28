// Спільне для роликів лекції «Профілювання з Pyroscope».
export { file, lines, unspot, terminal, newTerminal, quiet } from './monitoring-01-common.mjs';
export { run } from './monitoring-02-common.mjs';
import { open as openFolder } from './monitoring-01-common.mjs';

export const FOLDER = '/tmp/kostyl-cast-demo/pyroscope-demo';
export const open = (s) => openFolder(s, FOLDER);

export const GRAFANA = 'http://localhost:3000';

export const login = async (page) => {
  await page.addInitScript(() => localStorage.setItem('grafana.navigation.docked', 'false'));
  await page.goto(`${GRAFANA}/login`);
  await page.locator('input[name="user"]').fill('admin');
  await page.locator('input[name="password"]').fill('admin');
  await page.getByRole('button', { name: 'Log in' }).click();
  await page.getByRole('button', { name: 'Skip' }).click();
};

export const profile = (type, from = 'now-10m') => {
  const panes = {
    a: {
      datasource: 'pyroscope',
      queries: [{
        refId: 'A',
        datasource: { type: 'grafana-pyroscope-datasource', uid: 'pyroscope' },
        profileTypeId: type,
        labelSelector: '{service_name="shop"}',
        queryType: 'profile',
        groupBy: [],
      }],
      range: { from, to: 'now' },
    },
  };
  return `${GRAFANA}/explore?schemaVersion=1&orgId=1&panes=${encodeURIComponent(JSON.stringify(panes))}`;
};

export const CPU = 'process_cpu:cpu:nanoseconds:cpu:nanoseconds';
export const INUSE = 'memory:inuse_space:bytes:space:bytes';
export const ALLOC = 'memory:alloc_size:bytes:space:bytes';
