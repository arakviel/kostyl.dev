; Апаратне переривання таймера (IRQ0, вектор 8) і прапорець IF
bits 16
org 0x7C00

start:
    cli                             ; не можна переривати запис половини вектора
    xor ax, ax
    mov ds, ax
    mov ss, ax
    mov sp, 0x7C00
    mov ax, [8 * 4]                 ; запам'ятати обробник BIOS
    mov [old8], ax
    mov ax, [8 * 4 + 2]
    mov [old8 + 2], ax
    mov word [8 * 4], on_timer      ; поставити свій
    mov word [8 * 4 + 2], cs
    sti
    cld
    call serial_init

wait_five:
    hlt                             ; спати до наступного переривання
    cmp word [ticks], 5
    jb wait_five
    mov si, text_start
    call show

    cli                             ; IF = 0: таймер більше не перериває
    call delay
    mov si, text_cli
    call show

    sti                             ; IF = 1: відкладене переривання спрацює
    nop
    nop
    mov si, text_sti
    call show

    call delay
    mov si, text_again
    call show
    call power_off

show:                               ; друкує підпис DS:SI і лічильник
    call puts
    mov ax, [ticks]
    call puthex
    call newline
    ret

delay:                              ; порожній цикл: 20000 * 65536 повторень
    mov bx, 20000
.outer:
    xor cx, cx
.inner:
    loop .inner
    dec bx
    jnz .outer
    ret

; обробник таймера
on_timer:
    inc word [cs:ticks]             ; DS невідомий: звертаємося через CS
    jmp far [cs:old8]               ; передати далі обробнику BIOS

ticks:      dw 0
old8:       dd 0
text_start: db "start:        ticks ", 0
text_cli:   db "delay, IF=0:  ticks ", 0
text_sti:   db "after sti:    ticks ", 0
text_again: db "delay, IF=1:  ticks ", 0

%include "lib.inc"

times 510 - ($ - $$) db 0
dw 0xAA55
