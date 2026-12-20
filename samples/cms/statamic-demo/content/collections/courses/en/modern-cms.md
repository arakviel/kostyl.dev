---
id: c0000001-0001-4001-8001-000000000101
origin: c0000001-0001-4001-8001-000000000001
title: 'Modern Content Management Systems'
summary: 'Hands-on college course covering Publii 0.48, Ghost 6, Statamic 6 (Laravel 13), Directus, Strapi 5, and Payload CMS 3 on real local Docker stands.'
meta_title: 'Course: Modern CMS — IT-Academy'
meta_description: 'Learn Publii, Ghost 6, Statamic 6, Directus, Strapi, and Payload CMS with real projects.'
updated_by: 9b4e1a10-2026-4c00-a001-000000000001
updated_at: 1797693600
content:
  -
    type: paragraph
    content:
      -
        type: text
        text: 'This course covers the full spectrum of modern CMS architectures: from static desktop generators and hybrid publishing platforms to Laravel-based flat-file/Eloquent frameworks and TypeScript API-first systems.'
  -
    type: set
    attrs:
      id: set-callout-en-1
      values:
        type: callout
        tone: tip
        note_text: 'Every topic includes a live local stand (Docker or Laravel Herd) and production-ready architecture without legacy monoliths.'
  -
    type: set
    attrs:
      id: set-code-en-1
      values:
        type: code_block
        language: bash
        code: |
          composer create-project statamic/statamic it-academy
          cd it-academy && php please make:addon it-academy/course-insights
---
