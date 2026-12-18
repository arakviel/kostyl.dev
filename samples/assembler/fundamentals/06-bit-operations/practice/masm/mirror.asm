; calc(a) = молодший байт a з бітами у зворотному порядку
.code

calc PROC
    mov r9, rcx
    mov rax, 0              ; тут збереться дзеркальний байт
    mov r10, 8              ; лічильник бітів
next:
    shr r9b, 1              ; молодший біт a в CF
    rcl al, 1               ; CF входить в al праворуч
    dec r10
    jnz next
    ret
calc ENDP

END
