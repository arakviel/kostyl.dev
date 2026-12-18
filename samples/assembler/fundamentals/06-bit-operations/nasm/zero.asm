; чотири способи обнулити rax; результат завжди 0
section .text
global calc

calc:
    mov rax, 0
    mov eax, 0
    xor rax, rax
    xor eax, eax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
