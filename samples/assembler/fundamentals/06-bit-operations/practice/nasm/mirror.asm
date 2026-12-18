; calc(a) = молодший байт a з бітами у зворотному порядку
section .text
global calc

calc:
    mov r9, rdi
    mov rax, 0              ; тут збереться дзеркальний байт
    mov r10, 8              ; лічильник бітів
.next:
    shr r9b, 1              ; молодший біт a в CF
    rcl al, 1               ; CF входить в al праворуч
    dec r10
    jnz .next
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
