; завдання 1: найбільше число таблиці та його номер
.include "m328Pdef.inc"

.equ COUNT = 8

.dseg
maximum: .byte 1
index:   .byte 1

.cseg
.org 0
    ldi ZL, low(table * 2)
    ldi ZH, high(table * 2)
    clr r20                     ; найбільше досі
    clr r21                     ; його номер
    clr r22                     ; номер поточного
next:
    lpm r16, Z+
    cp r20, r16                 ; найбільше - поточне
    brsh keep                   ; найбільше >= поточного (без знака)
    mov r20, r16
    mov r21, r22
keep:
    inc r22
    cpi r22, COUNT
    brne next

    sts maximum, r20
    sts index, r21
stop:
    rjmp stop

table:
    .db 12, 200, 7, 99, 201, 130, 201, 5
