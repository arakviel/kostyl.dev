; calc(items, count) = сума квадратів елементів масиву long long
.code

calc PROC
    mov rax, 0                      ; сума
    mov r8, 0                       ; i = 0
check:
    cmp r8, rdx
    jge finish                      ; for (i = 0; i < count; i++)
    mov r9, [rcx + r8*8]            ; r9 = items[i]
    imul r9, r9
    add rax, r9
    inc r8
    jmp check
finish:
    ret
calc ENDP

END
