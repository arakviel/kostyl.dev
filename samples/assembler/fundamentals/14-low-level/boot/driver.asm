; Ядро-модель з таблицею драйверів. Ядро не знає, як влаштований пристрій:
; воно викликає функції з таблиці. Два драйвери: послідовний порт (порти) і VGA (пам'ять).
bits 16
org 0x7C00

struc driver                    ; дескриптор драйвера: ім'я та три адреси функцій
    .name:  resw 1
    .init:  resw 1
    .write: resw 1
endstruc

DRIVER_COUNT equ 2

start:
    cli
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    cld

    mov bx, drivers             ; таблиця зареєстрованих драйверів
    mov cx, DRIVER_COUNT
.each:
    mov bp, [bx]                ; BP -> дескриптор поточного драйвера
    call [bp + driver.init]     ; ініціалізація: єдине місце, що знає про налаштування пристрою
    mov si, msg_hello
    call kprint
    mov si, [bp + driver.name]
    call kprint
    mov si, msg_end
    call kprint
    add bx, 2
    loop .each

halt:
    hlt
    jmp halt

; kprint: надіслати рядок DS:SI драйверу, на який вказує BP
kprint:
    lodsb
    test al, al
    jz .done
    call [bp + driver.write]    ; виклик через таблицю: ядро не знає, що це за пристрій
    jmp kprint
.done:
    ret

; ---------- драйвер 1: послідовний порт (простір портів) ----------
COM1 equ 0x3F8

serial_init:
    pusha
    mov dx, COM1 + 3
    mov al, 0x80                ; DLAB = 1: відкрити регістри дільника
    out dx, al
    mov dx, COM1
    mov al, 1
    out dx, al                  ; дільник = 1: 115200 біт/с
    mov dx, COM1 + 1
    mov al, 0
    out dx, al
    mov dx, COM1 + 3
    mov al, 0x03                ; 8N1, DLAB = 0
    out dx, al
    popa
    ret

serial_write:                   ; AL = символ
    pusha
    mov bl, al
    mov dx, COM1 + 5
.wait:
    in al, dx                   ; регістр стану лінії
    test al, 0x20               ; передавач вільний?
    jz .wait
    mov al, bl
    mov dx, COM1
    out dx, al
    popa
    ret

; ---------- драйвер 2: текстовий режим VGA (відображення на пам'ять) ----------
VGA_SEG  equ 0xB800
VGA_ATTR equ 0x1F               ; білий на синьому

vga_init:
    pusha
    push es
    mov ax, VGA_SEG
    mov es, ax
    xor di, di
    mov cx, 80 * 25
    mov ax, (VGA_ATTR << 8) | ' '
    rep stosw                   ; очистити екран
    mov word [vga_pos], 0
    pop es
    popa
    ret

vga_write:                      ; AL = символ
    pusha
    push es
    cmp al, 13
    je .done                    ; повернення каретки ігноруємо
    cmp al, 10
    je .newline
    mov bx, VGA_SEG
    mov es, bx
    mov di, [vga_pos]
    mov ah, VGA_ATTR
    mov [es:di], ax             ; символ і колір одним записом
    add word [vga_pos], 2
    jmp .done
.newline:
    mov ax, [vga_pos]
    xor dx, dx
    mov cx, 160                 ; 80 клітинок по 2 байти
    div cx                      ; AX = номер рядка
    inc ax
    mul cx                      ; AX = початок наступного рядка
    mov [vga_pos], ax
.done:
    pop es
    popa
    ret

vga_pos: dw 0

; ---------- реєстрація ----------
serial_driver:
    dw name_serial, serial_init, serial_write
vga_driver:
    dw name_vga, vga_init, vga_write

drivers: dw serial_driver, vga_driver

name_serial: db "serial driver (ports 0x3F8-0x3FF)", 0
name_vga:    db "VGA driver (memory 0xB8000)", 0
msg_hello:   db "hello from the kernel through the ", 0
msg_end:     db 13, 10, 0

times 510 - ($ - $$) db 0
dw 0xAA55
