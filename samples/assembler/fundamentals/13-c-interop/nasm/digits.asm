; calc(a1, ..., a8): вісім параметрів як цифри одного десяткового числа
section .text
global calc

calc:
    mov rax, rdi                ; a1: RDI
    imul rax, rax, 10
    add rax, rsi                ; a2: RSI
    imul rax, rax, 10
    add rax, rdx                ; a3: RDX
    imul rax, rax, 10
    add rax, rcx                ; a4: RCX
    imul rax, rax, 10
    add rax, r8                 ; a5: R8
    imul rax, rax, 10
    add rax, r9                 ; a6: R9
    imul rax, rax, 10
    add rax, [rsp+8]            ; a7: стек, одразу над адресою повернення
    imul rax, rax, 10
    add rax, [rsp+16]           ; a8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
