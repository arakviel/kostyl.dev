; Перший етап: завантажувальний сектор (MBR). BIOS кладе його за адресою 0x7C00.
; Завдання: прочитати з диска другий етап і передати йому керування.
bits 16
org 0x7C00

STAGE2_ADDR    equ 0x7E00       ; одразу за першим сектором
STAGE2_SECTORS equ 2            ; розмір другого етапу в секторах

start:
    cli
    xor ax, ax
    mov ds, ax
    mov es, ax
    mov ss, ax
    mov sp, 0x7C00              ; стек росте вниз від початку коду
    sti
    cld
    mov [boot_drive], dl        ; BIOS передає номер диска в DL

    call serial_init
    mov si, msg_loaded
    call puts

    mov si, dap                 ; DS:SI -> пакет адреси диска
    mov ah, 0x42                ; int 0x13, функція 42h: читання за номером сектора (LBA)
    mov dl, [boot_drive]
    int 0x13
    jc disk_error               ; CF = 1: помилка, код у AH

    mov dl, [boot_drive]        ; другий етап теж має знати номер диска
    jmp 0x0000:STAGE2_ADDR      ; далекий перехід: CS = 0, IP = 0x7E00

disk_error:
    mov si, msg_error
    call puts
    mov al, 1
    out 0xF4, al                ; завершити емулятор
    hlt

%include "lib.inc"

msg_loaded: db "stage 1: sector 0 loaded at 0x7C00, reading stage 2", 13, 10, 0
msg_error:  db "stage 1: disk read failed", 13, 10, 0
boot_drive: db 0

dap:                            ; пакет адреси диска (Disk Address Packet)
    db 0x10                     ; розмір пакета: 16 байтів
    db 0                        ; зарезервовано
    dw STAGE2_SECTORS           ; скільки секторів прочитати
    dw STAGE2_ADDR              ; куди: зміщення
    dw 0                        ; куди: сегмент
    dq 1                        ; з якого сектора (LBA): сектор 0 уже в пам'яті

times 446 - ($ - $$) db 0       ; код має закінчитися до таблиці розділів
times 64 db 0                   ; таблиця розділів: 4 записи по 16 байтів, порожня
dw 0xAA55                       ; підпис
