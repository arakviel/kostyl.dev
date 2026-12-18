; завантажувальний сектор: друк рядка в COM1 з опитуванням регістра стану
bits 16
org 0x7C00

COM1      equ 0x3F8             ; регістр даних (передавання й приймання)
LCR       equ COM1 + 3          ; регістр керування лінією
LSR       equ COM1 + 5          ; регістр стану лінії
THR_EMPTY equ 0x20              ; біт 5 у LSR: передавач готовий прийняти байт

    cli                         ; переривання не потрібні
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00              ; стек нижче коду

    ; налаштування порту: 115200 біт/с, 8 біт даних, без парності, 1 стоп-біт
    mov dx, LCR
    mov al, 0x80                ; біт DLAB: відкрити регістри дільника
    out dx, al
    mov dx, COM1
    mov al, 1                   ; молодший байт дільника
    out dx, al
    mov dx, COM1 + 1
    mov al, 0                   ; старший байт дільника
    out dx, al
    mov dx, LCR
    mov al, 0x03                ; 8N1, DLAB = 0
    out dx, al

    mov si, message
next_char:
    mov bl, [si]                ; черговий символ рядка
    test bl, bl
    jz finish                   ; нульовий байт — кінець
    mov dx, LSR
wait_ready:
    in al, dx                   ; прочитати регістр стану
    test al, THR_EMPTY          ; передавач вільний?
    jz wait_ready               ; ні — читати знову
    mov al, bl
    mov dx, COM1
    out dx, al                  ; віддати символ контролеру
    inc si
    jmp next_char

finish:
    mov al, 0
    out 0xF4, al                ; isa-debug-exit: завершити QEMU
    hlt

message: db "Hello from port 3F8!", 13, 10, 0

times 510 - ($ - $$) db 0       ; доповнити нулями до 510 байтів
dw 0xAA55                       ; підпис завантажувального сектора
