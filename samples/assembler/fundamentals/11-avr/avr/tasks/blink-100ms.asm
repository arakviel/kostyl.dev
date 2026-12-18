; завдання 2: перемикання кожні 100 мс таймером 1
.include "m328Pdef.inc"

.equ TOP = 24999                ; 25000 тіків по 4 мкс = 100 мс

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
    ldi r16, (1 << WGM12) | (1 << CS11) | (1 << CS10)   ; CTC, дільник 64
    sts TCCR1B, r16
    ldi r16, 1 << OCIE1A
    sts TIMSK1, r16
    sei
main:
    rjmp main

timer1_compare:
    push r16
    ldi r16, 1 << PB5
    out PINB, r16
    pop r16
    reti
