; Обробник вектора 3 (int3) рахує точки зупинки
bits 16
org 0x7C00

start:
    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    mov word [3 * 4], on_breakpoint
    mov word [3 * 4 + 2], cs
    sti
    cld
    call serial_init

    int3
    int3
    int3

    mov si, text
    call puts
    mov ax, [count]
    call puthex
    call newline
    call power_off

on_breakpoint:
    inc word [cs:count]             ; iret відновить прапорці, змінені inc
    iret

count:      dw 0
text:       db "breakpoints: ", 0

%include "lib.inc"

times 510 - ($ - $$) db 0
dw 0xAA55
