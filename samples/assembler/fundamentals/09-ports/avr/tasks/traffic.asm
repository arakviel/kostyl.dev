; світлофор: червоний PB0, жовтий PB1, зелений PB2
.include "m328Pdef.inc"

.equ RED = 0x01                 ; маски бітів порту B
.equ YELLOW = 0x02
.equ GREEN = 0x04
.equ MS_LOOPS = 3999            ; 4 такти * 3999 + 4 = 16000 тактів = 1 мс

.org 0
    ldi r16, low(RAMEND)        ; стек — у кінці SRAM
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    ldi r16, RED | YELLOW | GREEN
    out DDRB, r16               ; три виходи однією інструкцією
loop:
    ldi r16, RED
    ldi r19, 8                  ; 8 * 250 мс = 2 с
    rcall show
    ldi r16, YELLOW
    ldi r19, 2                  ; 0,5 с
    rcall show
    ldi r16, GREEN
    ldi r19, 8                  ; 2 с
    rcall show
    rjmp loop

; засвітити маску r16 на r19 * 250 мс
show:
    out PORTB, r16
hold:
    ldi r18, 250
    rcall delay_ms
    dec r19
    brne hold
    ret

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
