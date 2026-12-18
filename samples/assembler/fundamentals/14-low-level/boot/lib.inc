; Спільні підпрограми реального режиму: вивід у COM1 через BIOS (int 0x14).

serial_init:
    mov ah, 0                   ; int 0x14, функція 0: налаштувати порт
    mov al, 0xE3                ; 9600 бод, 8 біт даних
    xor dx, dx                  ; 0 = COM1
    int 0x14
    ret

putc:                           ; друкує символ з AL
    pusha
    mov ah, 1                   ; int 0x14, функція 1: надіслати байт
    xor dx, dx
    int 0x14
    popa
    ret

puts:                           ; друкує рядок DS:SI, що закінчується нулем
    lodsb
    test al, al
    jz .done
    call putc
    jmp puts
.done:
    ret

puthex16:                       ; друкує AX чотирма шістнадцятковими цифрами
    pusha
    mov cx, 4
.next:
    rol ax, 4                   ; старша цифра переходить у молодші біти
    mov bx, ax
    and bx, 0x000F
    push ax
    mov al, [digits + bx]
    call putc
    pop ax
    loop .next
    popa
    ret

puthex32:                       ; друкує EAX вісьмома шістнадцятковими цифрами
    push eax
    shr eax, 16
    call puthex16               ; старші 16 бітів
    pop eax
    call puthex16               ; молодші 16 бітів
    ret

newline:
    push ax
    mov al, 13
    call putc
    mov al, 10
    call putc
    pop ax
    ret

digits: db "0123456789ABCDEF"
