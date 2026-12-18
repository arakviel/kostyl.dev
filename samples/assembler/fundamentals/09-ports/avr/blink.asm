; миготіння світлодіода на PB5 з періодом 1 секунда (кристал 16 МГц)
.include "m328Pdef.inc"

.equ LED = 5                    ; номер біта в порту B
.equ MS_LOOPS = 3999            ; 4 такти * 3999 + 4 = 16000 тактів = 1 мс

.org 0
    ldi r16, low(RAMEND)        ; стек — у кінці SRAM
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    sbi DDRB, LED               ; PB5 — вихід
loop:
    sbi PORTB, LED              ; увімкнути
    ldi r18, 250
    rcall delay_ms              ; 250 мс
    ldi r18, 250
    rcall delay_ms              ; ще 250 мс
    cbi PORTB, LED              ; вимкнути
    ldi r18, 250
    rcall delay_ms
    ldi r18, 250
    rcall delay_ms
    rjmp loop

; затримка r18 мілісекунд (1..255); псує r18, r24, r25
delay_ms:
    ldi r24, low(MS_LOOPS)      ; 1 такт
    ldi r25, high(MS_LOOPS)     ; 1 такт
wait_1ms:
    sbiw r24, 1                 ; 2 такти: r25:r24 = r25:r24 - 1
    brne wait_1ms               ; 2 такти з переходом, 1 без
    dec r18                     ; 1 такт
    brne delay_ms               ; 2 такти з переходом, 1 без
    ret
