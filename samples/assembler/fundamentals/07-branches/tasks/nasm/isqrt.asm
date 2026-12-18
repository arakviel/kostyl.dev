; calc(n) = цілий квадратний корінь з n (n >= 0)
section .text
global calc

calc:
    mov rax, 0                      ; r = 0
.check:
    lea r9, [rax + 1]
    imul r9, r9                     ; r9 = (r + 1) * (r + 1)
    cmp r9, rdi
    jg .finish                      ; while ((r + 1)^2 <= n)
    inc rax
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
