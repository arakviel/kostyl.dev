; сума елементів >= 128: з переходом і з cmov
.code

sum_branch PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
again:
    movsxd r9, dword ptr [rcx+r8*4]
    cmp r9, 128
    jl skip                         ; перехід залежить від даних
    add rax, r9
skip:
    inc r8
    cmp r8, rdx
    jb again
    ret
sum_branch ENDP

sum_cmov PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
next:
    movsxd r9, dword ptr [rcx+r8*4]
    xor r10d, r10d                  ; що додати, якщо елемент малий
    cmp r9, 128
    cmovge r10, r9                  ; інакше - сам елемент
    add rax, r10
    inc r8
    cmp r8, rdx
    jb next
    ret
sum_cmov ENDP

END
