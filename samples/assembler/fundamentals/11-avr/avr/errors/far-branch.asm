; умовний перехід дістає лише на -64..+63 слова
.include "m328Pdef.inc"

.org 0
start:
    dec r16
    brne finish
.org 100
finish:
    rjmp start
