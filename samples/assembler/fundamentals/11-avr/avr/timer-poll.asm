; миготіння за таймером 1: опитування прапорця збігу
.include "m328Pdef.inc"

.equ TOP = 31249                ; 31250 тіків по 16 мкс = 500 мс

.org 0
    sbi DDRB, PB5

    ldi r16, high(TOP)          ; спочатку старший байт
    sts OCR1AH, r16
    ldi r16, low(TOP)
    sts OCR1AL, r16
    ldi r16, (1 << WGM12) | (1 << CS12)     ; режим CTC, дільник 256
    sts TCCR1B, r16             ; таймер почав лічити

    ldi r17, 1 << PB5
loop:
    sbis TIFR1, OCF1A           ; прапорець збігу встановлено?
    rjmp loop
    sbi TIFR1, OCF1A            ; скинути прапорець записом одиниці
    out PINB, r17               ; перемкнути світлодіод
    rjmp loop
