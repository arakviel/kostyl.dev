; сума елементів >= 128: з переходом і з cmov
default rel
section .text
global sum_branch, sum_cmov

sum_branch:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
.again:
    movsxd r9, dword [rdi+r8*4]
    cmp r9, 128
    jl .skip                        ; перехід залежить від даних
    add rax, r9
.skip:
    inc r8
    cmp r8, rsi
    jb .again
    ret

sum_cmov:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
.next:
    movsxd r9, dword [rdi+r8*4]
    xor r10d, r10d                  ; що додати, якщо елемент малий
    cmp r9, 128
    cmovge r10, r9                  ; інакше - сам елемент
    add rax, r10
    inc r8
    cmp r8, rsi
    jb .next
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
