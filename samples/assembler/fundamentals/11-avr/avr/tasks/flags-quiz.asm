; спробуйте: які прапорці дасть 128 - 1
.include "m328Pdef.inc"

.org 0
    ldi r16, 128
    subi r16, 1
stop:
    rjmp stop
