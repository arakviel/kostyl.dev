; короткий спалах: 50 мс горить, 150 мс темно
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
    sbi PORTB, LED
    ldi r18, 50
    rcall delay_ms              ; 50 мс горить
    cbi PORTB, LED
    ldi r18, 150
    rcall delay_ms              ; 150 мс темно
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
