; calc(a, b, c) = старші 64 біти добутку a*b без знака
.code

calc PROC
    mov rax, rcx            ; rax = a
    mul rdx                 ; rdx:rax = rax * rdx
    mov rax, rdx            ; повертаємо старшу половину
    ret
calc ENDP

END
