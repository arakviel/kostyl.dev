; спробуйте: 23 * 17 + 1000 у парі r25:r24
.include "m328Pdef.inc"

.org 0
    ldi r16, 23
    ldi r17, 17
    mul r16, r17                ; r1:r0 = 391
    movw r24, r0                ; r25:r24 = 391
    subi r24, low(-1000)
    sbci r25, high(-1000)       ; 1391
    clr r1                      ; повернути r1 = 0 після mul
stop:
    rjmp stop
