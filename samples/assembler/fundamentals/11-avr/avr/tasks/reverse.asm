; спробуйте: записати рядок із Flash у SRAM задом наперед
.include "m328Pdef.inc"

.equ LENGTH = 5

.dseg
backward: .byte LENGTH

.cseg
.org 0
    ldi ZL, low(word * 2)
    ldi ZH, high(word * 2)
    ldi XL, low(backward + LENGTH)  ; X — одразу за кінцем буфера
    ldi XH, high(backward + LENGTH)
    ldi r18, LENGTH
next:
    lpm r16, Z+
    st -X, r16                      ; X = X - 1, потім запис
    dec r18
    brne next
stop:
    rjmp stop

word:
    .db "SRAM!", 0
