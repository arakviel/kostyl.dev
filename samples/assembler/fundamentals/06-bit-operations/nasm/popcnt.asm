; те саме, що hamming: інструкція popcnt
section .text
global calc

calc:
    mov rax, rdi
    xor rax, rsi
    popcnt rax, rax         ; кількість одиниць однією інструкцією
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
