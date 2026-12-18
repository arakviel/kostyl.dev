; calc(a1, ..., a8) = a1 - a2 + a3 - a4 + a5 - a6 + a7 - a8
section .text
global calc

calc:
    mov rax, rdi
    sub rax, rsi
    add rax, rdx
    sub rax, rcx
    add rax, r8
    sub rax, r9
    add rax, [rsp+8]
    sub rax, [rsp+16]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
