; calc(a, n) = біт n числа a (0 або 1)
section .text
global calc

calc:
    mov rax, 0              ; відповідь
    bt rdi, rsi             ; CF = біт n числа a
    adc rax, 0              ; rax = CF
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
