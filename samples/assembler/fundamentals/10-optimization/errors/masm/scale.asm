; масштаб в адресі буває лише 1, 2, 4 або 8
.code

calc PROC
    lea rax, [rcx*7]
    ret
calc ENDP

END
