; дані в SRAM і таблиці у Flash
.include "m328Pdef.inc"

.equ COUNT = 6                  ; кількість чисел у таблиці

.dseg                           ; сегмент даних: лише резервування в SRAM
sum:    .byte 2                 ; 16-бітна сума
buffer: .byte 8                 ; копія рядка

.cseg                           ; сегмент коду: пам'ять програм (Flash)
.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    clr r1                      ; r1 = 0 до кінця програми

; скопіювати рядок із Flash у SRAM разом із нулем
    ldi ZL, low(text * 2)       ; Z — адреса у Flash у байтах
    ldi ZH, high(text * 2)
    ldi XL, low(buffer)         ; X — адреса в SRAM
    ldi XH, high(buffer)
copy:
    lpm r16, Z+                 ; байт із Flash, Z = Z + 1
    st X+, r16                  ; байт у SRAM, X = X + 1
    tst r16                     ; це був нуль?
    brne copy

; додати шість байтів таблиці, сума 16-бітна
    ldi ZL, low(numbers * 2)
    ldi ZH, high(numbers * 2)
    clr r24                     ; молодший байт суми
    clr r25                     ; старший байт суми
    ldi r18, COUNT              ; лічильник циклу
add_next:
    lpm r16, Z+
    add r24, r16                ; молодші байти
    adc r25, r1                 ; старший байт: + 0 + перенесення
    dec r18
    brne add_next

    sts sum, r24                ; молодший байт за меншою адресою
    sts sum + 1, r25
stop:
    rjmp stop

text:
    .db "AVR", 0
numbers:
    .db 100, 150, 200, 50, 25, 10
