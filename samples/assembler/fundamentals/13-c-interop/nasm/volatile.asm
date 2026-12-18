; навмисна помилка: значення a тримають у R10 під час виклику printf
default rel
extern printf

section .rodata
fmt: db "a = %lld", 10, 0

section .text
global calc

calc:
    sub rsp, 8
    mov r10, rdi                ; R10 має право змінити будь-яка функція
    mov rsi, rdi
    lea rdi, [fmt]
    xor eax, eax
    call printf wrt ..plt
    mov rax, r10                ; що лишилося в R10?
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
