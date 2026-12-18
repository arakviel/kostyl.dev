; calc(x, lo, hi) = x, обмежене відрізком [lo; hi]
section .text
global calc

calc:
    mov rax, rdi                    ; rax = x
    cmp rax, rsi
    cmovl rax, rsi                  ; if (x < lo) rax = lo
    cmp rax, rdx
    cmovg rax, rdx                  ; if (rax > hi) rax = hi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
