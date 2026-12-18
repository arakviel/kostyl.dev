; перший елемент мінус останній
section .text
global calc
calc:
    mov rax, [rdi]
    mov rcx, rsi
    dec rcx
    sub rax, [rdi+rcx*8]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
