; calc(a, b, c) = старша половина 128-бітної суми a + b + c без знака
section .text
global calc

calc:
    mov rax, rdi
    mov r9, 0               ; кількість перенесень
    add rax, rsi
    adc r9, 0
    add rax, rdx
    adc r9, 0
    mov rax, r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
