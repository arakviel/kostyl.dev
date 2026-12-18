; кожне натискання перемикає світлодіод; брязкіт відсіюється паузою 20 мс
.include "m328Pdef.inc"

.equ LED = 5
.equ BTN = 2
.equ MS_LOOPS = 3999

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    sbi DDRB, LED
    sbi PORTD, BTN

wait_press:
    sbic PIND, BTN
    rjmp wait_press
    ldi r18, 20
    rcall delay_ms              ; перечекати брязкіт
    sbic PIND, BTN              ; досі натиснута?
    rjmp wait_press             ; ні: це була завада

    ldi r16, 1 << LED           ; маска: лише біт світлодіода
    out PINB, r16               ; запис 1 у біт PINB перемикає біт PORTB

wait_release:
    sbis PIND, BTN
    rjmp wait_release
    ldi r18, 20
    rcall delay_ms
    sbis PIND, BTN              ; досі відпущена?
    rjmp wait_release
    rjmp wait_press

delay_ms:
    ldi r24, low(MS_LOOPS)
    ldi r25, high(MS_LOOPS)
wait_1ms:
    sbiw r24, 1
    brne wait_1ms
    dec r18
    brne delay_ms
    ret
