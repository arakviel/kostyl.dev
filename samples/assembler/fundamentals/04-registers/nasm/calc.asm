; запис у молодші частини регістра RAX
section .text
global calc

calc:
    mov rax, -1             ; усі 64 біти дорівнюють 1
    mov al, 0x11            ; змінюється лише 1 байт
    mov ax, 0x2222          ; змінюються 2 байти
    mov eax, 0x33333333     ; старші 32 біти обнуляються
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
