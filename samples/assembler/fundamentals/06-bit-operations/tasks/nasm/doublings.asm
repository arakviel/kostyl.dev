; calc(a, b) = скільки разів подвоїти a, щоб стало більше за b; a > 0
section .text
global calc

calc:
    mov rax, 0              ; кількість подвоєнь
    mov r9, rdi
.next:
    cmp r9, rsi
    jg .done                ; уже більше за b
    add r9, r9              ; подвоїти
    inc rax
    jmp .next
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
