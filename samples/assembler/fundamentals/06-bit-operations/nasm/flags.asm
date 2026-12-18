; calc(a, b, c) = CF*10 + OF після a + b
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov r9, 0               ; сюди складемо відповідь
    add rax, rsi            ; a + b встановлює CF і OF
    jnc .check_of           ; CF = 0: перенесення не було
    mov r9, 10              ; mov не змінює прапорців, OF ще цілий
.check_of:
    jno .done               ; OF = 0: знакового переповнення не було
    add r9, 1               ; прапорці a + b більше не потрібні
.done:
    mov rax, r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
