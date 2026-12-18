; calc(a, r): a shl 3, a shr 1, a sar 1, a idiv 2
section .text
global calc

calc:
    mov rax, rdi
    shl rax, 3              ; a * 8
    mov [rsi], rax
    mov rax, rdi
    shr rax, 1              ; a / 2 без знака
    mov [rsi+8], rax
    mov rax, rdi
    sar rax, 1              ; a / 2 зі знаком, округлення вниз
    mov [rsi+16], rax
    mov rax, rdi
    cqo
    mov r9, 2
    idiv r9                 ; a / 2, округлення до нуля
    mov [rsi+24], rax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
