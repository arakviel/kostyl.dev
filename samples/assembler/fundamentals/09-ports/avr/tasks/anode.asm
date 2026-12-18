; індикатор зі СПІЛЬНИМ АНОДОМ: сегмент горить, коли біт дорівнює 0
.include "m328Pdef.inc"

.equ MS_LOOPS = 3999

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    ldi r16, 0xFF
    out DDRD, r16               ; увесь порт D — виходи

start:
    ldi r17, 0                  ; цифра, яку показуємо
next_digit:
    ldi ZL, low(digits * 2)     ; Z = адреса таблиці в байтах
    ldi ZH, high(digits * 2)
    ldi r16, 0
    add ZL, r17                 ; Z = Z + номер цифри
    adc ZH, r16
    lpm r16, Z                  ; прочитати байт із пам'яті програм
    com r16                     ; інвертувати всі біти
    out PORTD, r16              ; засвітити сегменти

    ldi r19, 4                  ; 4 * 250 мс = 1 с
hold:
    ldi r18, 250
    rcall delay_ms
    dec r19
    brne hold

    inc r17
    cpi r17, 10
    brlo next_digit             ; r17 < 10
    rjmp start

delay_ms:
    ldi r24, low(MS_LOOPS)
    ldi r25, high(MS_LOOPS)
wait_1ms:
    sbiw r24, 1
    brne wait_1ms
    dec r18
    brne delay_ms
    ret

; біти: 6..0 = g f e d c b a
digits:
    .db 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F
