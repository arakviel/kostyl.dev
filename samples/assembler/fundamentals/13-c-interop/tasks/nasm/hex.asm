; calc(a, b, c): друкує a і b шістнадцятковими, повертає c
default rel
extern printf

section .rodata
fmt: db "a = 0x%llX, b = 0x%llX", 10, 0

section .text
global calc

calc:
    push rbx
    mov rbx, rdx                ; c
    mov rdx, rsi                ; 3-й: b (спершу, поки RSI не змінено)
    mov rsi, rdi                ; 2-й: a
    lea rdi, [fmt]
    xor eax, eax
    call printf wrt ..plt
    mov rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
