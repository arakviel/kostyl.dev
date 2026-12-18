; calc(a) = a * 10 без множення
section .text
global calc

calc:
    mov rax, rdi
    shl rax, 1              ; 2a
    mov r9, rax
    shl rax, 2              ; 8a
    add rax, r9             ; 8a + 2a
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
