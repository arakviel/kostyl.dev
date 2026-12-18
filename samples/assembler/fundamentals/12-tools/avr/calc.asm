; 5 + 7 - 2 на ATmega328P, результат на виводах порту B
.include "m328Pdef.inc"

.cseg
.org 0
    ldi r16, 0xFF           ; усі виводи порту B — виходи
    out DDRB, r16

    ldi r16, 5
    ldi r17, 7
    ldi r18, 2
    add r16, r17            ; r16 = 12
    sub r16, r18            ; r16 = 10
    out PORTB, r16

done:
    rjmp done               ; програма мікроконтролера не завершується
