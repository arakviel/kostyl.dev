; rdx обнулено замість cqo: хибно для від'ємного діленого
section .text
global calc

calc:
    mov rax, -17            ; ділене
    mov rdx, 0              ; помилка: перед idiv потрібна cqo
    mov r9, 5
    idiv r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
