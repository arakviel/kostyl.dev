; calc(a, b) = менше з двох чисел без знака
.code

calc PROC
    mov rax, rcx
    cmp rax, rdx
    jbe finish                      ; без знака a <= b
    mov rax, rdx
finish:
    ret
calc ENDP

END
