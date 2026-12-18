; calc(text, i) = байт рядка з номером i
section .text
global calc

calc:
    movzx eax, byte [rdi + rsi]         ; один символ ASCII займає 1 байт
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
