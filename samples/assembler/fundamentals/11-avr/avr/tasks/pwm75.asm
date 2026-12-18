; спробуйте: заповнення 75 %
.include "m328Pdef.inc"

.org 0
    sbi DDRD, PD6
    ldi r16, 191                ; (191 + 1) / 256 = 75 %
    out OCR0A, r16
    ldi r16, (1 << COM0A1) | (1 << WGM01) | (1 << WGM00)
    out TCCR0A, r16
    ldi r16, (1 << CS01) | (1 << CS00)
    out TCCR0B, r16
stop:
    rjmp stop
