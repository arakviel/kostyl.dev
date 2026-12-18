; calc(x) = thrower(x) + x; даних для розмотування стека NASM не створює
extern thrower

section .text
global calc

calc:
    push rbx
    mov rbx, rdi
    call thrower wrt ..plt
    add rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
