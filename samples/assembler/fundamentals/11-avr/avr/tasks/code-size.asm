; спробуйте: машинні коди ldi
.include "m328Pdef.inc"

.org 0
    ldi r16, 0x5A
    ldi r31, 0x5A
    ldi r16, 0xFF
stop:
    rjmp stop
