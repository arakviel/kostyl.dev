; calc(a) = найбільше кратне 16, не більше за a
.code

calc PROC
    mov rax, rcx
    and rax, -16            ; обнулити 4 молодші біти
    ret
calc ENDP

END
