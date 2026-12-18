; Два власні вектори: 0x40 додає 41 до AX, 0x41 подвоює AX
bits 16
org 0x7C00

start:
    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    mov word [0x40 * 4], on_int40
    mov word [0x40 * 4 + 2], cs
    mov word [0x41 * 4], on_int41
    mov word [0x41 * 4 + 2], cs
    sti
    cld
    call serial_init

    mov ax, 1
    int 0x40                        ; 1 + 41 = 42
    int 0x41                        ; 42 * 2 = 84
    call puthex
    call newline
    call power_off

on_int40:
    add ax, 41
    iret

on_int41:
    add ax, ax
    iret

%include "lib.inc"

times 510 - ($ - $$) db 0
dw 0xAA55
