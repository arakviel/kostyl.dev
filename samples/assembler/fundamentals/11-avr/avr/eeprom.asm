; лічильник увімкнень у незалежній пам'яті EEPROM
.include "m328Pdef.inc"

.equ CELL = 0                   ; адреса комірки в EEPROM

.org 0
    ldi r16, low(RAMEND)
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    ldi r18, CELL
    rcall eeprom_read           ; r16 = вміст комірки
    cpi r16, 0xFF               ; чиста EEPROM читається як 0xFF
    brne counted
    clr r16
counted:
    inc r16
    rcall eeprom_write

    ldi r17, 1 << PB5
    out DDRB, r17
    out PORTB, r17              ; сигнал «готово»
stop:
    rjmp stop

; r18 = адреса (0..255) -> r16 = байт
eeprom_read:
    sbic EECR, EEPE             ; триває попередній запис?
    rjmp eeprom_read
    out EEARH, r1               ; r1 = 0 після скидання
    out EEARL, r18
    sbi EECR, EERE              ; почати читання
    in r16, EEDR
    ret

; записати байт r16 за адресою r18
eeprom_write:
    sbic EECR, EEPE
    rjmp eeprom_write
    out EEARH, r1
    out EEARL, r18
    out EEDR, r16
    in r19, SREG
    cli                         ; між двома sbi не має бути переривань
    sbi EECR, EEMPE             ; дозволити запис
    sbi EECR, EEPE              ; почати: не пізніше ніж за 4 такти
    out SREG, r19
    ret
