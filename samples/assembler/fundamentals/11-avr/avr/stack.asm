; виклик процедури та стек
.include "m328Pdef.inc"

.org 0
    ldi r16, low(RAMEND)        ; стек — у кінці SRAM
    out SPL, r16
    ldi r16, high(RAMEND)
    out SPH, r16

    ldi r16, 7                  ; аргумент процедури
    ldi r17, 0x55               ; значення, яке треба зберегти
    rcall triple
    mov r18, r16                ; результат: 21
stop:
    rjmp stop

; r16 = r16 * 3; інші регістри не змінює
triple:
    push r17                    ; зберегти r17
    mov r17, r16
    add r16, r17                ; r16 = 2x
    add r16, r17                ; r16 = 3x
    pop r17                     ; відновити r17
    ret
