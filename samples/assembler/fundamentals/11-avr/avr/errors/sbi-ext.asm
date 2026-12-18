; UCSR0B лежить за адресою 0xC1: sbi туди не дістає
.include "m328Pdef.inc"

.org 0
    sbi UCSR0B, TXEN0
