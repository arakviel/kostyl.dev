# Скріншоти та відео для лекцій

`lib.py` — спільні функції: відкрити VS Code Web чи сторінку в headless Chrome, пронумеровані позначки,
покадровий запис відео (2560×1440 @ 60 fps: mp4, webm, png-постер і контактний аркуш для перевірки).
`serve.sh` — запуск VS Code Web. `settings.json` — налаштування редактора для знімків.
`check_page.py` — перевірка сторінки лекції на dev-сервері.

```bash
sh tools/vscode-shots/serve.sh                      # VS Code Web на :8089
uv run --with playwright python my_shots.py         # скрипт зі знімками
uv run --with playwright python tools/vscode-shots/check_page.py /csharp/aspnet/quality/more-analyzers
```

Скрипт імпортує бібліотеку так:

```python
import sys; sys.path.insert(0, "tools/vscode-shots")
from lib import *
```

Правила:

- демо-папку копіюйте в окрему тимчасову директорію: VS Code змінює файли;
- у `settings.json` вимкнено autosave, інакше правки з відео лишаються на диску;
- повний кадр 1280 pt на сторінці не читається, знімки обрізають до потрібної області;
- після запису відкрийте контактний аркуш і перевірте підписи й підказки.

Якщо щось не так:

- VS Code Web пам'ятає вкладки й термінали попередніх запусків. Коли вони заважають, зупиніть
  `serve.sh` і запустіть знову; на початку скрипта виконуйте `View: Close All Editors` і
  `Terminal: Kill All Terminals`.
- Webview розширень (попередній перегляд, SARIF Viewer) порожній на знімку: відкривайте з
  `open_code(..., webview=True)`.
- Текст термінала не читається з `.xterm-rows` або знімок термінала порожній: у налаштуваннях
  демо-папки має бути `"terminal.integrated.gpuAcceleration": "off"` (є в `settings.json`).
