; миготіння за перериванням таймера 1
.include "m328Pdef.inc"

.equ TOP = 31249                ; 31250 тіків по 16 мкс = 500 мс

.org 0
    rjmp reset                  ; вектор скидання
.org OC1Aaddr
    rjmp timer1_compare         ; вектор «збіг A таймера 1»

.org INT_VECTORS_SIZE           ; код — після таблиці векторів
reset:
    ldi r16, low(RAMEND)        ; стек потрібен перериванням
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    sbi DDRB, PB5

    ldi r16, high(TOP)
    sts OCR1AH, r16
    ldi r16, low(TOP)
    sts OCR1AL, r16
    ldi r16, (1 << WGM12) | (1 << CS12)     ; CTC, дільник 256
    sts TCCR1B, r16
    ldi r16, 1 << OCIE1A        ; дозволити переривання за збігом
    sts TIMSK1, r16
    sei                         ; дозволити переривання загалом

main:
    rjmp main                   ; тут може бути будь-яка інша робота

timer1_compare:
    push r16
    in r16, SREG                ; зберегти прапорці
    push r16
    ldi r16, 1 << PB5
    out PINB, r16               ; перемкнути світлодіод
    pop r16
    out SREG, r16
    pop r16
    reti
