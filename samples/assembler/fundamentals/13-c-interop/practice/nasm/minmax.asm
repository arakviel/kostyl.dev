; MinMax calc(a, b, c): min у RAX, max у RDX
section .text
global calc

calc:                           ; RDI = a, RSI = b, RDX = c
    mov rax, rdi                ; min = a
    mov rcx, rdx                ; c
    mov rdx, rdi                ; max = a
    cmp rsi, rax
    cmovl rax, rsi
    cmp rcx, rax
    cmovl rax, rcx
    cmp rsi, rdx
    cmovg rdx, rsi
    cmp rcx, rdx
    cmovg rdx, rcx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
