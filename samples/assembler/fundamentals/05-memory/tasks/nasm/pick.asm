; calc(i) = numbers[3] + numbers[i]
default rel

section .data
numbers:    dd 10, 20, 30, 40, 50

section .text
global calc

calc:
    lea r8, [numbers]
    mov eax, [r8 + 12]              ; numbers[3]: зміщення 3 * 4
    add eax, [r8 + rdi*4]           ; numbers[i]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
