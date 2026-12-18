; calc(a, n) = a shl n; кількість позицій лише в cl
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov rcx, rdx            ; cl = молодший байт n
    shl rax, cl
    ret
calc ENDP

END
