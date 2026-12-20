---
id: c0000001-0001-4001-8001-000000000001
blueprint: course
title: 'Сучасні системи управління контентом'
level: intermediate
summary: 'Практичний курс із Publii 0.48, Ghost 6, Statamic 6 (Laravel 13), Directus, Strapi та Payload CMS на реальних локальних стендах.'
credits: 4
is_free: true
cover_image: courses/cms-cover.png
categories:
  - cms
  - backend
meta_title: 'Курс: Сучасні CMS — ІТ-Академія'
meta_description: 'Вивчення Publii, Ghost 6, Statamic 6, Directus, Strapi та Payload CMS у коледжі.'
noindex: false
updated_by: 9b4e1a10-2026-4c00-a001-000000000001
updated_at: 1797689434
content:
  -
    type: paragraph
    content:
      -
        type: text
        text: 'Курс охоплює повний спектр сучасних архітектур CMS: від desktop-генераторів статики до гібридних видавничих систем і універсальних фреймворків на Laravel та TypeScript.'
  -
    type: set
    attrs:
      id: set-callout-1
      values:
        type: callout
        tone: tip
        note_text: 'Кожна тема супроводжується живим локальним стендом (Docker або Laravel Herd) і реальною збіркою без застарілих монолітів.'
  -
    type: heading
    attrs:
      level: 2
    content:
      -
        type: text
        text: 'Швидкий старт локального стенду Statamic 6'
  -
    type: set
    attrs:
      id: set-code-1
      values:
        type: code_block
        language: bash
        code: |
          composer create-project statamic/statamic it-academy
          cd it-academy && php please make:user
          php artisan serve --port=8091
  -
    type: paragraph
    content:
      -
        type: text
        text: 'Після завершення модулів студенти проєктують власні Blueprints, шаблони Antlers і підключають Headless REST/GraphQL API.'
---
