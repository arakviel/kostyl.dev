; світлодіод на PB5 горить, поки натиснута кнопка між PD2 і GND
.include "m328Pdef.inc"

.equ LED = 5                    ; PB5, вивід 13
.equ BTN = 2                    ; PD2, вивід 2

.org 0
    sbi DDRB, LED               ; світлодіод — вихід
    cbi DDRD, BTN               ; кнопка — вхід
    sbi PORTD, BTN              ; увімкнути внутрішній підтягувальний резистор

loop:
    sbis PIND, BTN              ; біт = 1 (не натиснута) — пропустити rjmp
    rjmp pressed
    cbi PORTB, LED
    rjmp loop
pressed:
    sbi PORTB, LED
    rjmp loop
