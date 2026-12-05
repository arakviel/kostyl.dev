# amqp-14-topic-routing — сториборд

Голос: Gemini TTS (Puck). Музики немає, лише ефекти на видимих діях. 1920×1080 @ 60 fps.
Кадри: `boards/stills/`, аркуш: `boards/stills/_sheet.jpg`.

| # | Ритм | Кадр | Озвучення |
|---|---|---|---|
| 1 | hook | s01-hook | Producer не кладе повідомлення в чергу. |
| 2 | tension | s02-tension | Він віддає його в exchange і додає routing key. |
| 3 | reveal | s03-bindings | Topic exchange порівнює цей ключ із шаблоном кожного binding. |
| 4 | reveal | s04-star | Зірочка означає рівно одне слово, |
| 5 | reveal | s05-hash | решітка — будь-яку кількість. |
| 6 | proof | s06-order-failed | Тому order.failed підходить усім трьом чергам, |
| 7 | proof | s07-order-paid | order.paid — двом, |
| 8 | proof | s08-email-failed | email.failed — лише черзі з шаблоном зірочка крапка failed, |
| 9 | proof | s09-item-added | а order.item.added — лише черзі з решіткою. |
| 10 | payoff | s10-drop | Якщо не підійшов жоден шаблон, повідомлення мовчки зникає. |
| 11 | payoff | s11-mandatory | З прапорцем mandatory broker поверне його відправнику. |
| 12 | claim | s12-claim | Producer не знає про черги: маршрут задають binding. |

Дані: binding і чотири ключі — з таблиці статті. `email.sent` у кадрах 10–11 — умовний приклад.
