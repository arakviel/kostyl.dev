# Відео лекцій на YouTube (Unlisted)

## Одноразове налаштування

1. У [Google Cloud Console](https://console.cloud.google.com/) створіть проєкт і ввімкніть **YouTube Data API v3**.
2. OAuth consent screen: тип External, після налаштування переведіть у **In production**. У статусі Testing вхід діє лише 7 днів.
3. Credentials → Create credentials → OAuth client ID → **Desktop app**. Завантажений JSON покладіть у `~/.config/kostyl-youtube/client_secret.json`.
4. `python3 tools/youtube/youtube.py login`: відкриється браузер, виберіть канал. Google попередить про неперевірений застосунок.

Секрет і токен лежать поза репозиторієм. Не копіюйте їх у проєкт.

## Одне відео

```bash
python3 tools/youtube/youtube.py upload path/to/video.mp4 --title "Назва" --description "Опис"
```

Виводить ID. У лекцію:

```md
::youtube-video{id="ID" poster="/images/…-poster.jpg" title="Назва"}
::
```

## Перенесення старих

```bash
python3 tools/youtube/youtube.py migrate                      # перегляд, нічого не змінює
python3 tools/youtube/youtube.py migrate --apply --limit 5    # спершу мала партія
python3 tools/youtube/youtube.py migrate --apply --limit 100  # далі по добовій квоті
```

- Скрипт завантажує mp4, записує ID у `videos.json` і замінює блок `<video>` на `::youtube-video`. `videos.json` треба комітити.
- Повторний запуск пропускає вже завантажене.
- Квота API: 100 завантажень на добу. Канал має власний ліміт; на помилці скрипт зупиняється, продовжити можна наступного дня.
- Файли з `public/videos/` скрипт не видаляє. Видаляйте після перевірки сайту.
