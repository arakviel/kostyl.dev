; TCCR1B лежить за адресою 0x81: out туди не дістає
.include "m328Pdef.inc"

.org 0
    out TCCR1B, r16
