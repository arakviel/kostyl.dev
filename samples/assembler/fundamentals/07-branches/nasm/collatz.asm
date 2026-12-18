; calc(n) = кроки послідовності Коллатца від n до 1
section .text
global calc

calc:
    mov rax, 0                      ; кількість кроків
    mov r9, rdi                     ; r9 = n
.check:
    cmp r9, 1
    jle .finish                     ; while (n > 1)
    test r9, 1
    jz .halve
    lea r9, [r9 + r9*2 + 1]         ; непарне: n = 3n + 1
    jmp .counted
.halve:
    shr r9, 1                       ; парне: n = n / 2
.counted:
    inc rax
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
