; calc(a) = хвилини*100 + секунди для a секунд (a >= 0)
.code

calc PROC
    mov rax, rcx            ; rax = усього секунд
    cqo
    mov r9, 60
    idiv r9                 ; rax = хвилини, rdx = секунди
    imul rax, rax, 100
    add rax, rdx
    ret
calc ENDP

END
