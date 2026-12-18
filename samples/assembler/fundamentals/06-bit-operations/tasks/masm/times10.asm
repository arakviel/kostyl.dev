; calc(a) = a * 10 без множення
.code

calc PROC
    mov rax, rcx
    shl rax, 1              ; 2a
    mov r9, rax
    shl rax, 2              ; 8a
    add rax, r9             ; 8a + 2a
    ret
calc ENDP

END
