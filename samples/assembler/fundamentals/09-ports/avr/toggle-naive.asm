; кожне натискання перемикає світлодіод — БЕЗ захисту від брязкоту
.include "m328Pdef.inc"

.equ LED = 5
.equ BTN = 2

.org 0
    sbi DDRB, LED
    sbi PORTD, BTN              ; підтяжка; DDRD після скидання вже 0

wait_press:
    sbic PIND, BTN              ; біт = 0 (натиснута) — пропустити rjmp
    rjmp wait_press
    ldi r16, 1 << LED           ; маска: лише біт світлодіода
    out PINB, r16               ; запис 1 у біт PINB перемикає біт PORTB
wait_release:
    sbis PIND, BTN              ; біт = 1 (відпущена) — пропустити rjmp
    rjmp wait_release
    rjmp wait_press
