; завдання 4: номер увімкнення з EEPROM у послідовний порт
.include "m328Pdef.inc"

.equ UBRR = 103

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16
    ldi r16, low(UBRR)
    sts UBRR0L, r16
    ldi r16, 1 << TXEN0
    sts UCSR0B, r16

    rcall eeprom_read           ; r16 = комірка 0
    cpi r16, 0xFF
    brne counted
    clr r16
counted:
    inc r16
    rcall eeprom_write

    mov r20, r16                ; зберегти номер
    ldi ZL, low(title * 2)
    ldi ZH, high(title * 2)
    rcall uart_print
    mov r16, r20
    rcall print_byte
stop:
    rjmp stop

eeprom_read:
    sbic EECR, EEPE
    rjmp eeprom_read
    out EEARH, r1
    out EEARL, r1               ; адреса 0
    sbi EECR, EERE
    in r16, EEDR
    ret

eeprom_write:
    sbic EECR, EEPE
    rjmp eeprom_write
    out EEARH, r1
    out EEARL, r1
    out EEDR, r16
    sbi EECR, EEMPE             ; переривання вимкнені після скидання
    sbi EECR, EEPE
    ret

; r16 = число 0..255 -> три цифри та перевід рядка
print_byte:
    mov r18, r16
    ldi r19, 100
    rcall print_digit
    ldi r19, 10
    rcall print_digit
    mov r16, r18
    subi r16, -'0'
    rcall uart_send
    ldi r16, 13
    rcall uart_send
    ldi r16, 10
    rcall uart_send
    ret

; цифра = скільки разів r19 вміщується в r18; у r18 лишається остача
print_digit:
    ldi r16, '0'
count:
    cp r18, r19
    brlo digit_ready
    sub r18, r19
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

uart_print:
    lpm r16, Z+
    tst r16
    breq uart_print_end
    rcall uart_send
    rjmp uart_print
uart_print_end:
    ret

title:
    .db "Start ", 0, 0
