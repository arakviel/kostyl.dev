; помилка: printf не оголошено директивою EXTERN
.data
fmt BYTE "%lld", 10, 0

.code

calc PROC
    sub rsp, 40
    mov rdx, rcx
    lea rcx, [fmt]
    call printf
    add rsp, 40
    ret
calc ENDP

END
