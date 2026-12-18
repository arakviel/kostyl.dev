; calc(a) = молодший байт a як число без знака
section .text
global calc

calc:
    movzx rax, dil          ; старші біти rax = 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
