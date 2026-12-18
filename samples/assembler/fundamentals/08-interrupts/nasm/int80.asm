; calc(a, b, c): write через старий 32-бітний інтерфейс int 0x80 у 64-бітній програмі
default rel

section .data
message:    db "hello from asm", 10
MESSAGE_LEN equ $ - message

section .text
global calc

calc:
    push rbx                        ; RBX треба повернути
    mov eax, 4                      ; write у 32-бітній таблиці (не 1)
    mov ebx, 1                      ; 1: stdout
    lea rcx, [message]              ; 2: ядро візьме лише ECX, тобто половину адреси
    mov edx, MESSAGE_LEN            ; 3: скільки байтів
    int 0x80                        ; програмне переривання, вектор 128
    movsxd rax, eax                 ; результат 32-бітний, зі знаком
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
