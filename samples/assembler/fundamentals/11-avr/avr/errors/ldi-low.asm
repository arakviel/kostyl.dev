; ldi не працює з регістрами r0-r15
.include "m328Pdef.inc"

.org 0
    ldi r5, 10
