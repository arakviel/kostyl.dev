; calc(a, b) = перенесення під час додавання a + b без знака
section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi            ; CF = перенесення
    mov rax, 0              ; mov не чіпає прапорців
    adc rax, 0              ; rax = CF
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
