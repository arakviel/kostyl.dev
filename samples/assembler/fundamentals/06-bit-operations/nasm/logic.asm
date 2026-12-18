; calc(a, b, r): a and b, a or b, a xor b, not a
section .text
global calc

calc:
    mov rax, rdi
    and rax, rsi            ; 1 лише там, де 1 в обох
    mov [rdx], rax
    mov rax, rdi
    or rax, rsi             ; 1 там, де 1 хоч в одному
    mov [rdx+8], rax
    mov rax, rdi
    xor rax, rsi            ; 1 там, де біти різні
    mov [rdx+16], rax
    mov rax, rdi
    not rax                 ; усі біти навпаки
    mov [rdx+24], rax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
