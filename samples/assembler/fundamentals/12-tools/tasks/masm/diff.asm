; перший елемент мінус останній
.code
calc PROC
    mov rax, [rcx]
    mov r9, rdx
    dec r9
    sub rax, [rcx+r9*8]
    ret
calc ENDP
END
