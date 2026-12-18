; calc(a, b, c): a = 1 - ділення b / c, a = 2 - int3 і повернення b
default rel

section .text
global calc
global fault_address
global trap_address

calc:
    mov rax, rsi                    ; rax = b
    mov r9, rdx                     ; r9 = дільник
    cmp rdi, 2
    je trap_point
    cqo
fault_point:
    idiv r9                         ; виняток, якщо r9 = 0
    ret
trap_point:
    int3
    ret

fault_address:
    lea rax, [fault_point]          ; адреса інструкції idiv
    ret

trap_address:
    lea rax, [trap_point]           ; адреса інструкції int3
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
