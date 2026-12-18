; calc(a, b, c, d, e, f) = f - e
section .text
global calc

calc:
    mov rax, r9                 ; f: 6-й параметр
    sub rax, r8                 ; e: 5-й параметр
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
