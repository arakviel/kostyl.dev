; спробуйте: затримка пів секунди (8 000 000 тактів)
.include "m328Pdef.inc"

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    sbi DDRB, PB5
loop:
    sbi PORTB, PB5
    rcall delay_500ms
    cbi PORTB, PB5
    rcall delay_500ms
    rjmp loop

delay_500ms:
    ldi r18, 41
    ldi r19, 150
    ldi r20, 128
wait:
    dec r20
    brne wait
    dec r19
    brne wait
    dec r18
    brne wait
    ret
