; 16-бітна арифметика на 8-бітному процесорі
.include "m328Pdef.inc"

.org 0
    ldi r24, low(1000)          ; r25:r24 = 1000
    ldi r25, high(1000)
    ldi r26, low(2500)          ; r27:r26 = 2500
    ldi r27, high(2500)
    add r24, r26                ; молодші байти, C — перенесення
    adc r25, r27                ; старші байти + C: 3500

    subi r24, low(-500)         ; додати константу 500:
    sbci r25, high(-500)        ; відняти -500, разом 4000

    sbiw r24, 63                ; пара мінус константа 0..63: 3937

    ldi r16, 25
    ldi r17, 40
    mul r16, r17                ; r1:r0 = 1000
    movw r28, r0                ; скопіювати пару: Y = 1000

; ділення 200 на 7 повторним відніманням
    ldi r20, 200                ; ділене, потім остача
    clr r21                     ; частка
divide:
    cpi r20, 7
    brlo divided                ; остача менша за дільник
    subi r20, 7
    inc r21
    rjmp divide
divided:
stop:
    rjmp stop
