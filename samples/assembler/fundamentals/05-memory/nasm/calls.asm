; calc(години, хвилини, секунди) = час у секундах
section .text
global calc

calc:
    call to_seconds                 ; адреса наступної інструкції лягає в стек
    ret

to_seconds:
    call to_minutes                 ; rax = години*60 + хвилини
    imul rax, rax, 60
    add rax, rdx                    ; + секунди
    ret

to_minutes:
    imul rax, rdi, 60
    add rax, rsi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
