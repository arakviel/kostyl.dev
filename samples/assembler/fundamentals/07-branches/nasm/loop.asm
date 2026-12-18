; calc(a, n) = a * n повторним додаванням інструкцією loop (n >= 0)
section .text
global calc

calc:
    mov rax, 0                      ; сума
    mov rcx, rsi                    ; rcx = n, лічильник
    jrcxz .finish                   ; n = 0: цикл не виконувати
.body:
    add rax, rdi
    loop .body                      ; rcx = rcx - 1; якщо rcx != 0, перейти
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
