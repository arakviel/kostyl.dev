; годинник реального часу: порт 70h вибирає регістр, порт 71h читає його
bits 16
org 0x7C00

COM1      equ 0x3F8
LSR       equ COM1 + 5
CMOS_ADDR equ 0x70              ; регістр адреси (індексу)
CMOS_DATA equ 0x71              ; регістр даних

    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00

wait_update:
    mov al, 0x0A                ; регістр стану A
    out CMOS_ADDR, al
    in al, CMOS_DATA
    test al, 0x80               ; біт 7: годинник саме оновлюється
    jnz wait_update

    mov al, 0x04                ; години
    call print_register
    mov al, ':'
    call put_char
    mov al, 0x02                ; хвилини
    call print_register
    mov al, 13
    call put_char
    mov al, 10
    call put_char

    mov al, 0
    out 0xF4, al
    hlt

; al = номер регістра CMOS; друкує його значення двома цифрами
print_register:
    out CMOS_ADDR, al           ; спочатку вибрати регістр
    in al, CMOS_DATA            ; потім прочитати: BCD, 09 год = 0x09
    mov bl, al
    shr al, 4                   ; старша тетрада — десятки
    add al, '0'
    call put_char
    mov al, bl
    and al, 0x0F                ; молодша тетрада — одиниці
    add al, '0'
    call put_char
    ret

; al = символ; псує ah і dx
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
