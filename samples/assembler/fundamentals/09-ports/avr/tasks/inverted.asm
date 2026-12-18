; світлодіод горить, поки кнопку НЕ натиснуто
.include "m328Pdef.inc"

.equ LED = 5                    ; PB5, вивід 13
.equ BTN = 2                    ; PD2, вивід 2

.org 0
    sbi DDRB, LED               ; світлодіод — вихід
    cbi DDRD, BTN               ; кнопка — вхід
    sbi PORTD, BTN              ; увімкнути внутрішній підтягувальний резистор

loop:
    sbic PIND, BTN              ; біт = 0 (натиснута) — пропустити rjmp
    rjmp released
    cbi PORTB, LED
    rjmp loop
released:
    sbi PORTB, LED
    rjmp loop
