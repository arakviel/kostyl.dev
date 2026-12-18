; відображене на пам'ять введення-виведення: текстовий буфер VGA за адресою 0xB8000
bits 16
org 0x7C00

    cli
    cld
    mov ax, 0xB800              ; сегмент: 0xB800 * 16 = 0xB8000
    mov es, ax

    mov di, 0                   ; зміщення в буфері
    mov cx, 80 * 25             ; усі клітинки екрана
clear:
    mov word [es:di], 0x0720    ; пробіл сірим на чорному
    add di, 2
    dec cx
    jnz clear

    mov byte [es:0], 'M'        ; код символу
    mov byte [es:1], 0x0F       ; колір: білий на чорному
    mov word [es:2], 0x0A00 | 'M'   ; символ і колір одним записом
    mov word [es:4], 0x0E00 | 'I'
    mov word [es:6], 0x1F00 | 'O'   ; білий на синьому

stop:
    hlt
    jmp stop

times 510 - ($ - $$) db 0
dw 0xAA55
