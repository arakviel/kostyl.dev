; calc(a, b, c) = bonus + bonus - c
EXTERN bonus:QWORD

.code

calc PROC
    mov rax, bonus
    add rax, bonus
    sub rax, r8                     ; - c
    ret
calc ENDP

END
