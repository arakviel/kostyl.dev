; адреси коду, даних і стека під час запуску
default rel

section .data
marker:     dd 1

section .text
global calc
global data_address
global stack_address

calc:
    lea rax, [calc]                 ; адреса першої інструкції calc
    ret

data_address:
    lea rax, [marker]               ; адреса змінної
    ret

stack_address:
    mov rax, rsp                    ; адреса вершини стека
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
