; calc(a, b) = менше з двох чисел без знака
section .text
global calc

calc:
    mov rax, rdi
    cmp rax, rsi
    jbe .finish                     ; без знака a <= b
    mov rax, rsi
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
