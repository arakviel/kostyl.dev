; calc(a, n) = a shl n; кількість позицій лише в cl
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov rcx, rsi            ; cl = молодший байт n
    shl rax, cl
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
