; calc(a) = молодший байт a як число зі знаком
section .text
global calc

calc:
    movsx rax, dil          ; старші біти rax = знаковий біт dil
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
