; яскравість світлодіода на PD6 плавно наростає й спадає
.include "m328Pdef.inc"

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    sbi DDRD, PD6
    ldi r16, (1 << COM0A1) | (1 << WGM01) | (1 << WGM00)
    out TCCR0A, r16
    ldi r16, (1 << CS01) | (1 << CS00)
    out TCCR0B, r16

    clr r17                     ; поточна яскравість
up:
    out OCR0A, r17
    rcall pause
    inc r17
    brne up                     ; 0, 1, ..., 255
down:
    dec r17                     ; спершу 255
    out OCR0A, r17
    rcall pause
    tst r17
    brne down
    rjmp up

; близько 4 мс; псує r24, r25
pause:
    ldi r24, low(16000)
    ldi r25, high(16000)
pause_loop:
    sbiw r24, 1
    brne pause_loop
    ret
