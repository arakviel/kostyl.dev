; calc(a, b, c) = найбільше з трьох чисел без переходів
.code

calc PROC
    mov rax, rcx
    cmp rax, rdx
    cmovl rax, rdx                  ; rax = max(a, b)
    cmp rax, r8
    cmovl rax, r8                   ; rax = max(rax, c)
    ret
calc ENDP

END
