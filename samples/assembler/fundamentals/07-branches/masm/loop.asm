; calc(a, n) = a * n повторним додаванням інструкцією loop (n >= 0)
.code

calc PROC
    mov rax, 0                      ; сума
    mov r9, rcx                     ; r9 = a: rcx потрібен для лічильника
    mov rcx, rdx                    ; rcx = n
    jrcxz finish                    ; n = 0: цикл не виконувати
body:
    add rax, r9
    loop body                       ; rcx = rcx - 1; якщо rcx != 0, перейти
finish:
    ret
calc ENDP

END
