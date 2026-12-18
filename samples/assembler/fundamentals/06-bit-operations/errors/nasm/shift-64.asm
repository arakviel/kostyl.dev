; зсув 64-бітного регістра на 64 позиції
section .text
global calc

calc:
    mov rax, rdi
    shl rax, 64             ; процесор бере лише 6 молодших бітів: 64 -> 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
