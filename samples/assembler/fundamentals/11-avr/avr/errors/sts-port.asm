; ПАСТКА: PORTB — адреса вводу-виводу 0x05, а sts чекає адресу пам'яті даних.
; Асемблюється без помилок, але байт потрапляє в регістр r5.
.include "m328Pdef.inc"

.org 0
    sbi DDRB, PB5
    ldi r16, 1 << PB5
    sts PORTB, r16              ; треба out PORTB, r16
stop:
    rjmp stop
