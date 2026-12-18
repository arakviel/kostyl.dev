; calc(a, b, c) = середнє за величиною з трьох чисел
.code

calc PROC
    mov rax, rcx
    cmp rax, rdx
    cmovg rax, rdx                  ; rax = min(a, b)
    mov r9, rcx
    cmp r9, rdx
    cmovl r9, rdx                   ; r9 = max(a, b)
    cmp r9, r8
    cmovg r9, r8                    ; r9 = min(max(a, b), c)
    cmp rax, r9
    cmovl rax, r9                   ; rax = max(min(a, b), r9)
    ret
calc ENDP

END
