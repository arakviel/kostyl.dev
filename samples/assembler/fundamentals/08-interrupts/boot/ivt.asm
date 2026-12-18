; Завантажувальний сектор: читає таблицю векторів переривань реального режиму
bits 16
org 0x7C00                          ; BIOS завантажує сектор за цією адресою

start:
    cli                             ; поки стек не готовий, переривання заборонені
    xor ax, ax
    mov ds, ax                      ; DS = 0: таблиця векторів починається з адреси 0
    mov ss, ax
    mov sp, 0x7C00                  ; стек росте вниз від початку програми
    sti
    cld                             ; lodsb рухається вперед
    call serial_init

    mov si, list
next_vector:
    lodsb                           ; al = номер вектора
    cmp al, 0xFF
    je finish
    xor ah, ah
    push si

    push ax
    mov si, text_int
    call puts
    pop ax
    call puthex                     ; номер

    mov bx, ax
    shl bx, 2                       ; кожен запис має 4 байти: адреса = номер * 4
    mov si, text_arrow
    call puts
    mov ax, [bx + 2]                ; сегмент
    call puthex
    mov al, ':'
    call putc
    mov ax, [bx]                    ; зміщення
    call puthex
    call newline

    pop si
    jmp next_vector

finish:
    call power_off

list:       db 0x00, 0x01, 0x03, 0x04, 0x06, 0x08, 0x09, 0x10, 0x13, 0x14, 0x16, 0x19, 0xFF
text_int:   db "int ", 0
text_arrow: db " -> ", 0

%include "lib.inc"

times 510 - ($ - $$) db 0           ; доповнити сектор нулями
dw 0xAA55                           ; ознака завантажувального сектора
