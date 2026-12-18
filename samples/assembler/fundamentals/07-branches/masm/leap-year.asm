; calc(year) = днів у році: (year % 4 == 0 && year % 100 != 0) || year % 400 == 0
.code

calc PROC
    mov r10, rcx                    ; r10 = year
    test r10, 3                     ; два молодші біти = остача від ділення на 4
    jnz common_year                 ; не ділиться на 4
    mov rax, r10
    cqo
    mov r9, 100
    idiv r9                         ; rdx = year % 100
    cmp rdx, 0
    jne leap_year                   ; ділиться на 4 і не ділиться на 100
    mov rax, r10
    cqo
    mov r9, 400
    idiv r9                         ; rdx = year % 400
    cmp rdx, 0
    jne common_year
leap_year:
    mov rax, 366
    ret
common_year:
    mov rax, 365
    ret
calc ENDP

END
