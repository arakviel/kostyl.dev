; calc(a, b, c) = c - b + a: значення проходять через стек
section .text
global calc

calc:
    push rdi                ; покласти a
    push rsi                ; покласти b
    push rdx                ; покласти c
    pop rax                 ; rax = c (останнє покладене)
    pop r9                  ; r9 = b
    sub rax, r9             ; rax = c - b
    pop r9                  ; r9 = a
    add rax, r9             ; rax = c - b + a
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
