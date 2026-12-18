; calc(a, b, c, d, e, f) = f - e
.code

calc PROC
    mov rax, [rsp+48]           ; f: 6-й параметр
    sub rax, [rsp+40]           ; e: 5-й параметр
    ret
calc ENDP

END
