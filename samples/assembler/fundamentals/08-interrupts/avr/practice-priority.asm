; Пріоритет: запити INT1 та INT0 чекають одночасно, першим обробляється INT0
.include "m328Pdef.inc"

.org 0x0000
    rjmp reset
.org INT0addr
    rjmp int0_isr
.org INT1addr
    rjmp int1_isr

.org INT_VECTORS_SIZE
reset:
    ldi r16, high(RAMEND)
    out SPH, r16
    ldi r16, low(RAMEND)
    out SPL, r16

    sbi DDRD, PD2                   ; INT0
    sbi DDRD, PD3                   ; INT1
    ldi r16, (1<<ISC01)|(1<<ISC00)|(1<<ISC11)|(1<<ISC10)
    sts EICRA, r16
    ldi r16, (1<<INTF0)|(1<<INTF1)
    out EIFR, r16                   ; скинути старі запити
    ldi r16, (1<<INT0)|(1<<INT1)
    out EIMSK, r16
    clr r20                         ; порядок обробки

    sbi PORTD, PD3                  ; спочатку запит INT1
    sbi PORTD, PD2                  ; потім запит INT0
    nop
    nop
    sei                             ; обидва чекали: тепер їх можна прийняти
    nop                             ; після sei виконується ще одна інструкція
    nop                             ; між двома обробниками - теж
    nop
    nop
done:
    rjmp done                       ; кінець програми

int0_isr:
    push r16
    in r16, SREG
    push r16
    swap r20                        ; попередні записи - у старшу половину
    ori r20, 1
    pop r16
    out SREG, r16
    pop r16
    reti

int1_isr:
    push r16
    in r16, SREG
    push r16
    swap r20
    ori r20, 2
    pop r16
    out SREG, r16
    pop r16
    reti
