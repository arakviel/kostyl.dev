; Зовнішнє переривання INT0 на ATmega328P зі збереженням SREG
.include "m328Pdef.inc"

.org 0x0000
    rjmp reset                      ; вектор RESET
.org INT0addr                       ; 0x0002: вектор INT0
    rjmp int0_isr

.org INT_VECTORS_SIZE               ; код починається після таблиці векторів
reset:
    ldi r16, high(RAMEND)           ; стек: кінець SRAM
    out SPH, r16
    ldi r16, low(RAMEND)
    out SPL, r16

    sbi DDRD, PD2                   ; PD2 (вхід INT0) - вихід: сигнал створимо самі
    ldi r16, (1<<ISC01)|(1<<ISC00)  ; INT0 за наростанням сигналу
    sts EICRA, r16
    sbi EIFR, INTF0                 ; скинути запит, що міг виникнути раніше
    sbi EIMSK, INT0                 ; дозволити саме INT0
    clr r17                         ; лічильник переривань
    sei                             ; дозволити переривання загалом: I = 1

    ldi r18, 5
    cpi r18, 5                      ; Z = 1: r18 дорівнює 5
    sbi PORTD, PD2                  ; 0 -> 1 на PD2: запит INT0
    nop                             ; тут відбувається переривання
    nop
    breq equal                      ; Z мусить лишитися 1
    ldi r19, 0                      ; сюди - лише якщо обробник зіпсував Z
    rjmp done
equal:
    ldi r19, 1
done:
    rjmp done                       ; кінець програми

int0_isr:
    push r16                        ; зберегти робочий регістр
    in r16, SREG                    ; прочитати прапорці
    push r16                        ; і зберегти їх
    inc r17                         ; змінює Z
    pop r16
    out SREG, r16                   ; відновити прапорці
    pop r16
    reti                            ; повернутися й знову встановити I
