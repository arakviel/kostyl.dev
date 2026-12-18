; затримка рівно 1 секунда при 16 МГц: три вкладені лічильники
.include "m328Pdef.inc"

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    sbi DDRB, PB5
loop:
    sbi PORTB, PB5
    rcall delay_1s
    cbi PORTB, PB5
    rcall delay_1s
    rjmp loop

; 16 000 000 тактів без урахування rcall і ret; псує r18, r19, r20
delay_1s:
    ldi r18, 82                 ; старший лічильник
    ldi r19, 43                 ; середній
    ldi r20, 0                  ; молодший: 0 означає 256 проходів
wait:
    dec r20
    brne wait
    dec r19
    brne wait
    dec r18
    brne wait
    rjmp PC + 1                 ; 2 такти нічого
    rjmp PC + 1                 ; ще 2
    ret
