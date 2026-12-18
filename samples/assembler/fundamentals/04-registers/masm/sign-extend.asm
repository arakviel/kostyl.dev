; calc(a) = молодший байт a як число зі знаком
.code

calc PROC
    movsx rax, cl           ; старші біти rax = знаковий біт cl
    ret
calc ENDP

END
