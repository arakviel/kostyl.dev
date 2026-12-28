// Спільні дії для роликів лекції «Спостережуваність».
export const FOLDER = '/tmp/kostyl-cast-demo/observability-demo';
export const GRAFANA = 'http://localhost:3000';

/** Підсвічує рядки редактора: від рядка з текстом `first` до рядка з текстом `last`. */
export async function lines(s, first, last = first) {
  const view = s.page.locator('.monaco-editor .view-lines .view-line');
  const editor = await s.page.locator('.part.editor').boundingBox();
  const find = async (text) => {
    const found = view.filter({ hasText: text }).first();
    return (await found.count()) ? found.boundingBox() : null;
  };
  await s.page.evaluate(() => window.vgSpot(null));
  await s.page.mouse.move(editor.x + editor.width / 2, editor.y + editor.height / 2);
  let a = await find(first);
  let b = await find(last);
  // редактор малює лише видимі рядки: гортаємо, доки обидві межі не з'являться в кадрі
  for (let turn = 0; turn < 60 && !(a && b && b.y + b.height < editor.y + editor.height - 8); turn++) {
    await s.page.mouse.wheel(0, 48);
    await s.wait(90);
    a = await find(first);
    b = await find(last);
  }
  s.pointer = { x: editor.x + editor.width / 2, y: editor.y + editor.height / 2 };
  await s.wait(250);
  a = await find(first);
  b = await find(last);
  await s.page.evaluate((box) => window.vgSpot(box), {
    x: editor.x + 48,
    y: a.y - 3,
    width: editor.width - 64,
    height: b.y + b.height - a.y + 6,
  });
}

export const unspot = (s) => s.spot(null);

export async function file(s, name, line = 1) {
  await unspot(s);
  await s.openFile(name);
  await s.gotoLine(line);
  // редактор відновлює попередню прокрутку й доїжджає до рядка не одразу
  await s.wait(900);
}

export async function terminal(s, command, wait = 1500) {
  await s.page.keyboard.type(command, { delay: 45 });
  await s.wait(400);
  await s.page.keyboard.press('Enter');
  await s.wait(wait);
}

export async function newTerminal(s) {
  await unspot(s);
  await s.command('Terminal: Kill All Terminals');
  await s.command('Terminal: Create New Terminal');
  await s.command('View: Toggle Maximized Panel');
  await s.wait(1200);
}

/** Вхід у Grafana за кадром, меню згорнуте. */
export async function login(page) {
  await page.addInitScript(() => localStorage.setItem('grafana.navigation.docked', 'false'));
  await page.goto(`${GRAFANA}/login`);
  await page.getByLabel('Email or username').fill('admin');
  await page.locator('input[name=password]').fill('admin');
  await page.getByRole('button', { name: 'Log in' }).click();
  await page.getByText('Skip', { exact: true }).click();
  await page.waitForTimeout(2000);
}

export function explore(uid, query, from = 'now-15m') {
  const panes = { a: { datasource: uid, queries: [{ refId: 'A', datasource: { uid }, ...query }], range: { from, to: 'now' } } };
  return `${GRAFANA}/explore?schemaVersion=1&orgId=1&panes=${encodeURIComponent(JSON.stringify(panes))}`;
}

/** VS Code без спливних повідомлень розширень. */
export async function quiet(s) {
  await s.command('Notifications: Toggle Do Not Disturb Mode');
  await s.command('Notifications: Clear All Notifications');
  // повідомлення про помилки розширень показуються й у режимі «не турбувати»
  await s.page.addStyleTag({ content: '.notifications-toasts { display: none !important }' });
}

/** Відкриває власну демо-папку й довіряє їй: без довіри термінал бере особистий профіль shell. */
export async function open(s, folder = FOLDER) {
  await s.page.goto(`http://localhost:8089/?folder=${encodeURIComponent(folder)}`);
  await s.page.locator('.monaco-workbench').waitFor({ timeout: 120000 });
  await s.wait(8000);
  const restricted = s.page.getByText('Restricted Mode').first();
  if (await restricted.isVisible()) {
    await s.command('Workspaces: Manage Workspace Trust');
    await s.wait(2000);
    const trust = s.page.getByRole('button', { name: 'Trust', exact: true }).first();
    if (await trust.isVisible()) {
      await trust.click();
      await s.wait(3000);
    }
    await s.page.keyboard.press('Escape');
    await s.wait(1000);
  }
  await s.command('View: Close All Editors');
  await s.wait(8000);
  // вкладка Welcome відкривається із запізненням
  await s.command('View: Close All Editors');
  if (await restricted.isVisible()) throw new Error('VS Code досі в Restricted Mode');
}
