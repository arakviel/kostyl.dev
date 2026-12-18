; помилка: виклик функції зі спільної бібліотеки без wrt ..plt
default rel
extern printf

section .rodata
fmt: db "%lld", 10, 0

section .text
global calc

calc:
    sub rsp, 8
    mov rsi, rdi
    lea rdi, [fmt]
    xor eax, eax
    call printf
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
