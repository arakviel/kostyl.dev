; calc(a) = молодший байт a як число без знака
.code

calc PROC
    movzx rax, cl           ; старші біти rax = 0
    ret
calc ENDP

END
