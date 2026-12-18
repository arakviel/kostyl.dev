; Спільні підпрограми для прикладів завантажувального сектора.
; Текст виводиться в послідовний порт COM1 засобами BIOS (int 0x14).

serial_init:
    mov ah, 0                       ; int 0x14, функція 0: налаштувати порт
    mov al, 0xE3                    ; 9600 бод, 8 біт даних
    xor dx, dx                      ; номер порту: 0 = COM1
    int 0x14
    ret

putc:                               ; друкує символ з AL
    pusha
    mov ah, 1                       ; int 0x14, функція 1: надіслати байт
    xor dx, dx
    int 0x14
    popa
    ret

puts:                               ; друкує рядок DS:SI, що закінчується нулем
    lodsb                           ; al = [si], si = si + 1
    test al, al
    jz .done
    call putc
    jmp puts
.done:
    ret

puthex:                             ; друкує AX чотирма шістнадцятковими цифрами
    pusha
    mov cx, 4                       ; чотири цифри
.next:
    rol ax, 4                       ; старша цифра переходить у молодші біти
    mov bx, ax
    and bx, 0x000F
    push ax
    mov al, [cs:digits + bx]
    call putc
    pop ax
    loop .next
    popa
    ret

newline:
    push ax
    mov al, 13
    call putc
    mov al, 10
    call putc
    pop ax
    ret

power_off:                          ; вимкнути емулятор (пристрій isa-debug-exit)
    mov al, 0
    mov dx, 0xF4
    out dx, al                      ; запис у порт: про це лекція 9
    cli
    hlt

digits: db "0123456789ABCDEF"
