; a*b + c: мінімальна функція для main.cpp
.code

calc PROC
    mov rax, rcx
    imul rax, rdx
    add rax, r8
    ret
calc ENDP

END
