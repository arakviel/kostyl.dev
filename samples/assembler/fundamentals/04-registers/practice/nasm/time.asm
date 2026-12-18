; calc(a) = хвилини*100 + секунди для a секунд (a >= 0)
section .text
global calc

calc:
    mov rax, rdi            ; rax = усього секунд
    cqo
    mov r9, 60
    idiv r9                 ; rax = хвилини, rdx = секунди
    imul rax, rax, 100
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
