; ШІМ таймера 0 на виводі PD6 (OC0A), заповнення 25 %
.include "m328Pdef.inc"

.org 0
    sbi DDRD, PD6               ; OC0A має бути виходом

    ldi r16, 63                 ; (63 + 1) / 256 = 25 %
    out OCR0A, r16
    ldi r16, (1 << COM0A1) | (1 << WGM01) | (1 << WGM00)    ; Fast PWM
    out TCCR0A, r16
    ldi r16, (1 << CS01) | (1 << CS00)                      ; дільник 64
    out TCCR0B, r16

stop:
    rjmp stop                   ; сигнал формує таймер, не програма
