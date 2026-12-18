; calc(n) = цілий квадратний корінь з n (n >= 0)
.code

calc PROC
    mov rax, 0                      ; r = 0
check:
    lea r9, [rax + 1]
    imul r9, r9                     ; r9 = (r + 1) * (r + 1)
    cmp r9, rcx
    jg finish                       ; while ((r + 1)^2 <= n)
    inc rax
    jmp check
finish:
    ret
calc ENDP

END
