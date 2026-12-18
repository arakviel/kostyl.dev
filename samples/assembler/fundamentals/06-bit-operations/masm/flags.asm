; calc(a, b, c) = CF*10 + OF після a + b
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov r9, 0               ; сюди складемо відповідь
    add rax, rdx            ; a + b встановлює CF і OF
    jnc check_of            ; CF = 0: перенесення не було
    mov r9, 10              ; mov не змінює прапорців, OF ще цілий
check_of:
    jno done                ; OF = 0: знакового переповнення не було
    add r9, 1               ; прапорці a + b більше не потрібні
done:
    mov rax, r9
    ret
calc ENDP

END
