; calc(a, b, c) = a + b - c
.code

calc PROC
    mov rax, ecx        ; помилка: різні розміри операндів
    add rax, rdx        ; rax = a + b
    sub rax, r8         ; rax = a + b - c
    ret
calc ENDP

END
