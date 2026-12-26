# kostyl.dev — Agent Instructions

## Video Production (HyperFrames / HTML → MP4)

> **Відео-інструкції (запис дій на екрані з голосом)** — окремий скіл [`.agents/skills/screencast-guides/SKILL.md`](.agents/skills/screencast-guides/SKILL.md); правила нижче (60 fps, 12–15 слів, палітра сцен) стосуються анімованих відео.

Для всіх відео (`<!-- VIDEO … -->` у лекціях або окремих роликів) **обов'язково** дотримуйся дизайн-системи зі скіла [`.agents/skills/college-videos/SKILL.md`](.agents/skills/college-videos/SKILL.md).

### 1. Render Pipeline & Composition
- **Роздільна здатність і FPS:** `1920×1080` @ **`60 fps`** (основний стандарт), `1080×1920` @ **`60 fps`** (вертикальні Shorts/Reels).
- **Безпечні поля:** `96 px` (`80 px` мінімум для vertical).
- **Ліміт тексту:** не більше **12–15 слів** на одному слайді / сцені.
- **Мінімальний шрифт:** основний текст і субтитри **≥ 36 px** (моно/службові підписи ≥ 32 px).
- **Предметність:** малюй елементи наближеними до реальності в плоскому стилі (сервер із індикаторами, UI застосунку, поштовий конверт, браузер/термінал із `mockups/`, іконки з `icons/`), а не безликі підписані прямокутники.

### 2. Palette & Typography
- **Шрифти:** `Outfit` (700, заголовки 72 px / субтитри 54 px) + `JetBrains Mono` (код, термінал, великі числа).
- **Палітра («плаский з м'якою глибиною»):**
  - Фон `--ground`: `#0A0B17` (суцільний + радіальні відблиски, без лінійних градієнтів).
  - Панелі `--panel`: `#0F1120` (VS Code Dark+ для коду — `#1E1E1E`).
  - Акценти за ролями: `--gold` `#F2B230` (ключове), `--blue` `#7C86D0` (техніка/потік), `--lav` `#AEB6E8` (люди), `--green` `#4ADE9A` (успіх), `--red` `#FF4D6D` (помилка), `--ink` `#EDEFF7`, `--mu` `#8B90B0`.

### 3. Motion Physics & Ambient Life
- **Заборонено** стандартний `ease-in-out`. Використовуй:
  - **Поява (Expo Out):** `cubic-bezier(0.16, 1, 0.3, 1)` (GSAP `expo.out`).
  - **Мікро-пружність бейджів/карток:** `cubic-bezier(0.34, 1.56, 0.64, 1)` (переліт 2–3 %).
  - **Стагерінг:** `40–70 ms` між сусідніми елементами.
- **Scene-by-Scene:** розбивай ролик на короткі сцени по **3–6 с** (`compositions/s1…sN.html`), не роби суцільний 60–90 с моноліт.
- **Ambient Motion:** легкий дрейф (`scale(1) → scale(1.03)` або рух відблисків), *shimmer*-відблиск на рамці важливої картки, `blur(4px)` + затемнення фону під модалками.
- **Code Focus & Діаграми:** неактивні рядки коду затемнюй (`opacity: 0.35`), підсвічуй лише 2–3 активні рядки; потоки в SVG-схемах анімуй через `stroke-dashoffset` (у парі з легким рухом вузлів).

### 4. Local Media Assets (`/Users/arakviel/Work/media-assets/`)
Не генеруй іконки, мокапи чи звуки «з нуля» — бери готові локальні асети:
- **Звук (`sfx/`):** 113 нормалізовані `.wav` (`48 kHz`, `-11.7…-16.7 dBFS`) — каталог [`/Users/arakviel/Work/media-assets/sfx/INDEX.md`](/Users/arakviel/Work/media-assets/sfx/INDEX.md).
- **Іконки (`icons/`):** **Phosphor Icons** SVG (`regular/` та `duotone/`).
- **Фонові патерни (`patterns/`):** `dot-grid.svg`, `line-grid.svg`, `cross-grid.svg`, `radial-glow-kostyl.svg`.
- **Мокапи й CSS-токени (`mockups/`):** `tokens-and-motion.css`, `macos-vscode.html`, `terminal-window.html`, `browser-window.html`.

### 5. Workflow Rules
- **Ask before building, preview before publishing:** питай про голос/музику до збірки й не публікуй у `public/` без схвалення прев'ю (якщо автор не дав явний «без прев'ю»).
- Не видаляй і не перезаписуй існуючі медіа (`anim-*` тощо). Не коміть без прямої команди.
