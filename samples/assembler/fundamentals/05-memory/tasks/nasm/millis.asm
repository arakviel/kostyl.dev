; calc(години, хвилини, секунди) = час у мілісекундах
section .text
global calc

calc:
    call to_milliseconds
    ret

to_milliseconds:
    call to_seconds
    imul rax, rax, 1000
    ret

to_seconds:
    call to_minutes
    imul rax, rax, 60
    add rax, rdx
    ret

to_minutes:
    imul rax, rdi, 60
    add rax, rsi
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
