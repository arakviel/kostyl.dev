; увімкнути світлодіод на PB5 (вивід 13 плати Arduino Uno)
.include "m328Pdef.inc"

.org 0
    sbi DDRB, 5                 ; біт 5 у DDRB = 1: PB5 працює на вихід
    sbi PORTB, 5                ; біт 5 у PORTB = 1: на виводі 5 В, світлодіод горить
stop:
    rjmp stop                   ; мікроконтролеру нікуди виходити
