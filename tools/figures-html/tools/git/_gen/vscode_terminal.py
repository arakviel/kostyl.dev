import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).parent))
from shot import build

D = Path(__file__).resolve().parents[1] / "command-line" / "terminal-and-shell"

build(D / "05-vscode-terminal-panel.html", "_raw/vscode-terminal.jpg",
      crop=(332, 548, 1356, 820), scale=1.0,
      marks=[(606, 570, 76, 28, "a", "tl"), (1140, 570, 46, 28, "b", "tl"), (1186, 570, 36, 28, "g", "tr"),
             (350, 621, 244, 18, "a", "tr"), (350, 640, 164, 30, "g", "tr")],
      legend=[("a", "Вкладка <code>Terminal</code> нижньої панелі. Відкривається сполученням <code>Ctrl+`</code>."),
              ("b", "Назва shell, який працює у відкритій вкладці (тут <code>zsh</code>)."),
              ("g", "Кнопка <code>+</code> відкриває нову вкладку, стрілка поруч відкриває меню профілів."),
              ("a", "Prompt: папка, у якій відкрито термінал. Це корінь проєкту <code>dev-notes</code>."),
              ("g", "Команда <code>echo $0</code> і її вивід: VS Code запускає shell за повним шляхом, тому видно <code>/opt/homebrew/bin/zsh</code>.")])

build(D / "06-vscode-profile-menu.html", "_raw/vscode-menu.jpg",
      crop=(930, 500, 1356, 840), scale=1.7,
      marks=[(962, 533, 244, 22, "a", "tr"), (962, 612, 244, 44, "b", "tr"), (962, 757, 244, 24, "g", "tr")],
      legend=[("a", "<code>New Terminal</code> відкриває нову вкладку з shell за замовчуванням (так само, як кнопка <code>+</code>)."),
              ("b", "Профілі shell, доступні в системі. Вибір відкриває нову вкладку з потрібним shell."),
              ("g", "<code>Select Default Profile</code> змінює shell, який відкриватимуть нові вкладки.")])

build(D / "07-vscode-default-profile.html", "_raw/vscode-picker.jpg",
      crop=(390, 56, 970, 312), scale=1.6,
      marks=[(402, 95, 553, 42, "a", "tl"), (402, 138, 553, 160, "b", "tr"), (932, 95, 22, 20, "g", "tr")],
      legend=[("a", "Профілі, налаштовані у VS Code. У Windows тут стоять <code>Git Bash</code> і <code>PowerShell</code>."),
              ("b", "Shell, які VS Code знайшов у системі самостійно."),
              ("g", "Шестерня відкриває налаштування профілю.")])
