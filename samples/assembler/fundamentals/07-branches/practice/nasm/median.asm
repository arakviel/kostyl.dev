; calc(a, b, c) = середнє за величиною з трьох чисел
section .text
global calc

calc:
    mov rax, rdi
    cmp rax, rsi
    cmovg rax, rsi                  ; rax = min(a, b)
    mov r9, rdi
    cmp r9, rsi
    cmovl r9, rsi                   ; r9 = max(a, b)
    cmp r9, rdx
    cmovg r9, rdx                   ; r9 = min(max(a, b), c)
    cmp rax, r9
    cmovl rax, r9                   ; rax = max(min(a, b), r9)
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
