; друкує скан-коди, доки не натиснуто Esc (код 01)
bits 16
org 0x7C00

COM1        equ 0x3F8
LSR         equ COM1 + 5
KBD_DATA    equ 0x60
KBD_STATUS  equ 0x64
OUTPUT_FULL equ 0x01            ; біт 0: у порту 60h лежить непрочитаний байт

    cli                         ; інакше байт забере обробник BIOS
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00

    mov al, '>'                 ; готові приймати клавіші
    call put_char

poll:
    in al, KBD_STATUS
    test al, OUTPUT_FULL
    jz poll                     ; даних немає — питати знову
    in al, KBD_DATA             ; забрати скан-код
    mov cl, al                  ; запам'ятати код: print_hex змінює al
    call print_hex
    cmp cl, 0x01                ; натиснуто Esc?
    jne poll

    mov al, 13
    call put_char
    mov al, 10
    call put_char
    mov al, 0
    out 0xF4, al
    hlt

; al = байт; друкує дві шістнадцяткові цифри та пробіл
print_hex:
    mov bl, al
    shr al, 4
    call print_digit
    mov al, bl
    and al, 0x0F
    call print_digit
    mov al, ' '
    call put_char
    ret

print_digit:
    add al, '0'
    cmp al, '9'
    jbe .ready
    add al, 'A' - '0' - 10      ; 10..15 — літери A..F
.ready:
    call put_char
    ret

put_char:
    mov ah, al
    mov dx, LSR
.wait:
    in al, dx
    test al, 0x20
    jz .wait
    mov al, ah
    mov dx, COM1
    out dx, al
    ret

times 510 - ($ - $$) db 0
dw 0xAA55
