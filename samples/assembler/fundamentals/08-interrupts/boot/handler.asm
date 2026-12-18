; Власні обробники: програмне переривання 0x40 і виняток ділення (вектор 0)
bits 16
org 0x7C00

start:
    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    mov word [0 * 4], on_divide     ; вектор 0: зміщення обробника
    mov word [0 * 4 + 2], cs        ; вектор 0: сегмент обробника
    mov word [0x40 * 4], on_int40   ; вектор 0x40
    mov word [0x40 * 4 + 2], cs
    sti
    cld
    call serial_init

    mov ax, 1
    int 0x40                        ; виклик власного обробника
    call puthex                     ; AX після повернення
    call newline

    mov ax, 100
    mov bl, 0                       ; дільник 0
fault:
    div bl                          ; виняток: керування отримає on_divide
    call puthex                     ; AL = частка, AH = остача
    call newline
    call power_off

; обробник int 0x40: додає 41 до AX
on_int40:
    add ax, 41
    iret                            ; зняти IP, CS, FLAGS і повернутися

; обробник ділення на нуль: друкує адреси та замінює дільник
on_divide:
    push bp
    mov bp, sp                      ; [bp+2] = IP, [bp+4] = CS, [bp+6] = FLAGS
    pusha                           ; зберегти регістри перерваної програми
    mov si, text_saved
    call puts
    mov ax, [bp + 2]                ; адреса повернення зі стека
    call puthex
    mov si, text_fault
    call puts
    mov ax, fault
    call puthex
    call newline
    popa
    mov bl, 7                       ; новий дільник
    pop bp
    iret                            ; повторити div

text_saved: db "divide error: saved IP ", 0
text_fault: db ", div at ", 0

%include "lib.inc"

times 510 - ($ - $$) db 0
dw 0xAA55
