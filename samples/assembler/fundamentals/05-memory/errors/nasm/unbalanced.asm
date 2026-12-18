; помилка під час запуску: push без pop перед ret
section .text
global calc

calc:
    push rdi            ; зберегли a
    mov rax, rdi
    add rax, rsi
    ret                 ; ret візьме зі стека a замість адреси повернення

section .note.GNU-stack noalloc noexec nowrite progbits
