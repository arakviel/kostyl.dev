; DDRB, PORTB, PINB крок за кроком
.include "m328Pdef.inc"

.org 0
    ldi r16, 0x03
    out DDRB, r16               ; PB0, PB1 — виходи, решта — входи
    ldi r16, 0x05
    out PORTB, r16              ; PB0 = 1; на вході PB2 — підтяжка
    ldi r16, 0x02
    out PINB, r16               ; запис 1 у біт PINB перемикає біт PORTB
    cbi PORTB, 0                ; PB0 = 0
    cbi PORTB, 2                ; вимкнути підтяжку PB2
    sbi DDRB, 2                 ; PB2 тепер вихід
stop:
    rjmp stop
