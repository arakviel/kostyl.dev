; calc(f, x) = f(f(x))
section .text
global calc

calc:                           ; RDI = адреса функції, RSI = x
    push rbx
    mov rbx, rdi                ; адреса потрібна ще раз після виклику
    mov rdi, rsi
    call rbx                    ; f(x)
    mov rdi, rax
    call rbx                    ; f(f(x))
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
