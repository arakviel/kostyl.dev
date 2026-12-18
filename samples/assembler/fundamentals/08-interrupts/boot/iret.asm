; Для покрокового перегляду в GDB: що відбувається під час int і iret
bits 16
org 0x7C00

start:
    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    mov word [0x40 * 4], handler
    mov word [0x40 * 4 + 2], cs
    sti

    mov ax, 1
    mov cx, 7
    xor bx, bx                      ; ZF = 1
    int 0x40
    mov bx, ax                      ; bx = 42
    cli
    hlt

handler:
    push cx                         ; зберегти регістр, який змінимо
    mov cx, 41
    add ax, cx                      ; ax = 42, ZF = 0
    pop cx                          ; повернути CX
    iret

times 510 - ($ - $$) db 0
dw 0xAA55
