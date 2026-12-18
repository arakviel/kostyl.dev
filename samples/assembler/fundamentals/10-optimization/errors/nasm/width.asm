; регістри різної ширини в одній інструкції
default rel
section .text
global calc

calc:
    vpaddd ymm0, xmm1, ymm2
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
