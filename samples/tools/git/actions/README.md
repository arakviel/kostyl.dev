# Приклади модуля «GitHub Actions»

Лекції: https://kostyl.dev/tools/git/github-actions

Основа — сайт із папки `../dev-notes`. Кожна папка `NN-…` додає те, що з'являється в лекції номер `NN`.

```bash
./apply.sh 1 ~/dev-notes-ci
cd ~/dev-notes-ci
git init -b main
```

Далі створіть порожній репозиторій на GitHub і запуште копію в нього: запуски з'являться на вкладці Actions.

Локально workflow запускає [act](https://nektosact.com/), потрібен Docker:

```bash
act push
```
