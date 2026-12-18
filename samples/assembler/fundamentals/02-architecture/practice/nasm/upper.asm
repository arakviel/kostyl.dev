; calc(a, b, c): код малої латинської літери -> код великої; b і c не використовуються
section .text
global calc

calc:
    mov rax, rdi        ; rax = код малої літери
    sub rax, 32         ; різниця між a та A в ASCII
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
