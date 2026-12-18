; те саме миготіння, але між перериваннями процесор спить
.include "m328Pdef.inc"

.equ TOP = 31249

.org 0
    rjmp reset
.org OC1Aaddr
    rjmp timer1_compare

.org INT_VECTORS_SIZE
reset:
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    sbi DDRB, PB5

    ldi r16, high(TOP)
    sts OCR1AH, r16
    ldi r16, low(TOP)
    sts OCR1AL, r16
    ldi r16, (1 << WGM12) | (1 << CS12)
    sts TCCR1B, r16
    ldi r16, 1 << OCIE1A
    sts TIMSK1, r16

    ldi r16, 1 << SE            ; режим Idle (SM2..0 = 000), сон дозволено
    out SMCR, r16
    sei

main:
    sleep                       ; ядро стоїть, таймер працює
    rjmp main                   ; сюди — після обробника

timer1_compare:
    push r16
    ldi r16, 1 << PB5           ; ldi та out не змінюють SREG
    out PINB, r16
    pop r16
    reti
