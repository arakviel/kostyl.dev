; calc(a, b, c): код малої латинської літери -> код великої; b і c не використовуються
.code

calc PROC
    mov rax, rcx        ; rax = код малої літери
    sub rax, 32         ; різниця між a та A в ASCII
    ret
calc ENDP

END
