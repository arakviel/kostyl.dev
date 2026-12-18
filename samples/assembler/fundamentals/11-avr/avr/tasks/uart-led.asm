; завдання 3: команди з послідовного порту керують світлодіодом
.include "m328Pdef.inc"

.equ UBRR = 103                 ; 9600 біт/с

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    ldi r16, low(UBRR)
    sts UBRR0L, r16
    ldi r16, (1 << RXEN0) | (1 << TXEN0)
    sts UCSR0B, r16
    sbi DDRB, PB5

loop:
    rcall uart_receive
    cpi r16, '1'
    breq turn_on
    cpi r16, '0'
    breq turn_off
    rjmp loop                   ; інші байти пропустити
turn_on:
    sbi PORTB, PB5
    ldi ZL, low(text_on * 2)
    ldi ZH, high(text_on * 2)
    rcall uart_print
    rjmp loop
turn_off:
    cbi PORTB, PB5
    ldi ZL, low(text_off * 2)
    ldi ZH, high(text_off * 2)
    rcall uart_print
    rjmp loop

uart_receive:
    lds r16, UCSR0A
    sbrs r16, RXC0
    rjmp uart_receive
    lds r16, UDR0
    ret

uart_send:
    lds r17, UCSR0A
    sbrs r17, UDRE0
    rjmp uart_send
    sts UDR0, r16
    ret

uart_print:
    lpm r16, Z+
    tst r16
    breq uart_print_end
    rcall uart_send
    rjmp uart_print
uart_print_end:
    ret

text_on:
    .db "LED ON", 13, 10, 0, 0
text_off:
    .db "LED OFF", 13, 10, 0
