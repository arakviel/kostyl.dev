; спробуйте: переривання щомілісекунди від таймера 0
.include "m328Pdef.inc"

.org 0
    rjmp reset
.org OC0Aaddr
    rjmp tick

.org INT_VECTORS_SIZE
reset:
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    sbi DDRB, PB5
    ldi r20, 250                ; лічильник мілісекунд

    ldi r16, 249                ; 250 тіків по 4 мкс = 1 мс
    out OCR0A, r16
    ldi r16, 1 << WGM01         ; режим CTC
    out TCCR0A, r16
    ldi r16, (1 << CS01) | (1 << CS00)      ; дільник 64
    out TCCR0B, r16
    ldi r16, 1 << OCIE0A
    sts TIMSK0, r16
    sei
main:
    rjmp main

tick:
    push r16
    in r16, SREG
    push r16
    dec r20
    brne tick_end
    ldi r20, 250
    ldi r16, 1 << PB5
    out PINB, r16               ; кожні 250 мс
tick_end:
    pop r16
    out SREG, r16
    pop r16
    reti
