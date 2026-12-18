; один вимір напруги на вході ADC0 (PC0, вивід A0)
.include "m328Pdef.inc"

.dseg
result: .byte 2

.cseg
.org 0
    ldi r16, 1 << REFS0         ; опорна напруга AVcc (5 В), канал 0
    sts ADMUX, r16
    ldi r16, (1 << ADEN) | (1 << ADPS2) | (1 << ADPS1) | (1 << ADPS0)
    sts ADCSRA, r16             ; увімкнути АЦП, такт 16 МГц / 128

measure:
    lds r16, ADCSRA
    ori r16, 1 << ADSC          ; почати перетворення
    sts ADCSRA, r16
wait:
    lds r16, ADCSRA
    sbrc r16, ADSC              ; біт скинувся — результат готовий
    rjmp wait

    lds r24, ADCL               ; спочатку молодший байт
    lds r25, ADCH               ; потім старші два біти
    sts result, r24
    sts result + 1, r25
    rjmp measure
