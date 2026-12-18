; calc(i) = numbers[i], а для номера поза масивом -1
.data
numbers     DWORD 10, 20, 30, 40, 50

.code

calc PROC
    cmp rcx, 5
    jae outside             ; без знака: i >= 5 або i від'ємне
    lea r8, [numbers]
    movsxd rax, DWORD PTR [r8 + rcx*4]
    ret
outside:
    mov rax, -1
    ret
calc ENDP

END
