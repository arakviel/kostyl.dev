; непарна кількість байтів у .db
.include "m328Pdef.inc"

.org 0
    rjmp PC
data:
    .db 1, 2, 3
