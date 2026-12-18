; INT0 на будь-яку зміну сигналу: чотири зміни - чотири переривання
.include "m328Pdef.inc"

.org 0x0000
    rjmp reset
.org INT0addr
    rjmp int0_isr

.org INT_VECTORS_SIZE
reset:
    ldi r16, high(RAMEND)
    out SPH, r16
    ldi r16, low(RAMEND)
    out SPL, r16

    sbi DDRD, PD2
    ldi r16, (1<<ISC00)             ; будь-яка зміна сигналу
    sts EICRA, r16
    sbi EIFR, INTF0
    sbi EIMSK, INT0
    clr r17
    sei

    sbi PORTD, PD2                  ; 0 -> 1
    nop
    nop
    cbi PORTD, PD2                  ; 1 -> 0
    nop
    nop
    sbi PORTD, PD2                  ; 0 -> 1
    nop
    nop
    cbi PORTD, PD2                  ; 1 -> 0
    nop
    nop
done:
    rjmp done                       ; кінець програми

int0_isr:
    push r16
    in r16, SREG
    push r16
    inc r17
    pop r16
    out SREG, r16
    pop r16
    reti
