; послідовний порт: привітання та відлуння великими літерами
.include "m328Pdef.inc"

.equ F_CPU = 16000000
.equ BAUD = 9600
.equ UBRR = F_CPU / (16 * BAUD) - 1     ; 103

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    ldi r16, high(UBRR)         ; швидкість
    sts UBRR0H, r16
    ldi r16, low(UBRR)
    sts UBRR0L, r16
    ldi r16, (1 << RXEN0) | (1 << TXEN0)    ; приймач і передавач
    sts UCSR0B, r16
    ldi r16, (1 << UCSZ01) | (1 << UCSZ00)  ; 8 біт, 1 стоп-біт
    sts UCSR0C, r16

    ldi ZL, low(greeting * 2)
    ldi ZH, high(greeting * 2)
    rcall uart_print

echo:
    rcall uart_receive          ; r16 = прийнятий байт
    cpi r16, 'a'
    brlo send                   ; менше за 'a' — не мала літера
    cpi r16, 'z' + 1
    brsh send                   ; більше за 'z'
    subi r16, 'a' - 'A'         ; мала -> велика
send:
    rcall uart_send
    rjmp echo

; передати байт r16; псує r17
uart_send:
    lds r17, UCSR0A
    sbrs r17, UDRE0             ; регістр даних вільний?
    rjmp uart_send
    sts UDR0, r16
    ret

; дочекатися байта й повернути його в r16
uart_receive:
    lds r16, UCSR0A
    sbrs r16, RXC0              ; є прийнятий байт?
    rjmp uart_receive
    lds r16, UDR0
    ret

; передати рядок із Flash, Z — його адреса в байтах; псує r16, r17
uart_print:
    lpm r16, Z+
    tst r16
    breq uart_print_end
    rcall uart_send
    rjmp uart_print
uart_print_end:
    ret

greeting:
    .db "Hello from AVR!", 13, 10, 0
