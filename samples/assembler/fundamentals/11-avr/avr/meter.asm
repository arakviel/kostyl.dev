; потенціометр на A0 керує яскравістю світлодіода на PD6,
; значення АЦП двічі на секунду йде в послідовний порт
.include "m328Pdef.inc"

.equ UBRR = 103                 ; 9600 біт/с при 16 МГц

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

; послідовний порт: лише передавач
    ldi r16, low(UBRR)
    sts UBRR0L, r16
    ldi r16, 1 << TXEN0
    sts UCSR0B, r16             ; формат 8N1 стоїть після скидання

; ШІМ на PD6
    sbi DDRD, PD6
    ldi r16, (1 << COM0A1) | (1 << WGM01) | (1 << WGM00)
    out TCCR0A, r16
    ldi r16, (1 << CS01) | (1 << CS00)
    out TCCR0B, r16

; АЦП, канал 0
    ldi r16, 1 << REFS0
    sts ADMUX, r16
    ldi r16, (1 << ADEN) | (1 << ADPS2) | (1 << ADPS1) | (1 << ADPS0)
    sts ADCSRA, r16

loop:
    rcall adc_read              ; r25:r24 = 0..1023
    movw r20, r24               ; копія для яскравості
    lsr r21                     ; 16-бітний зсув на 2: 0..255
    ror r20
    lsr r21
    ror r20
    out OCR0A, r20
    rcall print_number          ; друкує r25:r24
    ldi r18, 5
wait_half:
    rcall delay_100ms
    dec r18
    brne wait_half
    rjmp loop

; r25:r24 = результат перетворення; псує r16
adc_read:
    lds r16, ADCSRA
    ori r16, 1 << ADSC
    sts ADCSRA, r16
adc_wait:
    lds r16, ADCSRA
    sbrc r16, ADSC
    rjmp adc_wait
    lds r24, ADCL
    lds r25, ADCH
    ret

; передати число r25:r24 (0..9999) чотирма цифрами та перевід рядка
print_number:
    ldi r22, low(1000)
    ldi r23, high(1000)
    rcall print_digit
    ldi r22, 100
    clr r23
    rcall print_digit
    ldi r22, 10
    rcall print_digit
    mov r16, r24                ; лишилися одиниці
    subi r16, -'0'              ; + '0'
    rcall uart_send
    ldi r16, 13
    rcall uart_send
    ldi r16, 10
    rcall uart_send
    ret

; скільки разів r23:r22 вміщується в r25:r24 — стільки й цифра
print_digit:
    ldi r16, '0'
count:
    cp r24, r22                 ; 16-бітне порівняння: cp, потім cpc
    cpc r25, r23
    brlo digit_ready
    sub r24, r22
    sbc r25, r23
    inc r16
    rjmp count
digit_ready:
    rcall uart_send
    ret

uart_send:
    lds r17, UCSR0A
    sbrs r17, UDRE0
    rjmp uart_send
    sts UDR0, r16
    ret

; 100 мс = 1 600 000 тактів; псує r24, r25, r26
delay_100ms:
    ldi r26, 100
delay_ms:
    ldi r24, low(3999)
    ldi r25, high(3999)
delay_loop:
    sbiw r24, 1
    brne delay_loop
    dec r26
    brne delay_ms
    ret
