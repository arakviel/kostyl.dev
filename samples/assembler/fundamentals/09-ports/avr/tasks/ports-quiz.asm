; які рівні будуть на виводах порту B?
.include "m328Pdef.inc"

.org 0
    ldi r16, 0x0F
    out DDRB, r16               ; PB0..PB3 — виходи, решта — входи
    ldi r16, 0x35
    out PORTB, r16
    nop                         ; вхід оновлюється із затримкою в такт
    in r17, PINB                ; прочитати фактичні рівні
stop:
    rjmp stop
