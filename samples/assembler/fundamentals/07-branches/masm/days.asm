; calc(month) = кількість днів у місяці невисокосного року; хибний номер - 0
.code

calc PROC
    mov rax, rcx
    dec rax                         ; 1..12 -> 0..11
    cmp rax, 11
    ja wrong                        ; без знака: менше 1 та більше 12
    cmp rcx, 2
    je february
    cmp rcx, 4                      ; case 4, 6, 9, 11 - спільна гілка
    je thirty
    cmp rcx, 6
    je thirty
    cmp rcx, 9
    je thirty
    cmp rcx, 11
    je thirty
    mov rax, 31                     ; default
    ret
february:
    mov rax, 28
    ret
thirty:
    mov rax, 30
    ret
wrong:
    mov rax, 0
    ret
calc ENDP

END
