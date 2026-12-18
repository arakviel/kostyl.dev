; calc(a) = a, у молодшому байті якого записано 0
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov al, 0               ; обнулити лише молодший байт
    ret
calc ENDP

END
