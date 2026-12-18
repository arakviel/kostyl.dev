; calc(op, x, y): 0 - x+y, 1 - x-y, 2 - x*y, 4 - 2*(x+y), інше - -1
default rel

section .text
global calc

calc:
    cmp rdi, 4
    ja .other                       ; без знака: відсіює і від'ємні op
    lea rax, [table]                ; rax = адреса таблиці
    jmp [rax + rdi*8]
.op_add:
    lea rax, [rsi + rdx]
    ret
.op_sub:
    mov rax, rsi
    sub rax, rdx
    ret
.op_mul:
    mov rax, rsi
    imul rax, rdx
    ret
.op_double:
    lea rax, [rsi + rdx]
    add rax, rax
    ret
.other:
    mov rax, -1
    ret

section .data
table: dq calc.op_add, calc.op_sub, calc.op_mul, calc.other, calc.op_double

section .note.GNU-stack noalloc noexec nowrite progbits
