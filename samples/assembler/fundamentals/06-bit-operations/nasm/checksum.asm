; calc(a) = xor усіх восьми байтів a
section .text
global calc

calc:
    mov r9, rdi             ; r9 = a, по черзі всі 8 байтів
    mov rax, 0
    mov r10, 8              ; лічильник байтів
.next:
    xor al, r9b             ; додати молодший байт у суму
    ror r9, 8               ; наступний байт стає молодшим
    dec r10
    jnz .next
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
