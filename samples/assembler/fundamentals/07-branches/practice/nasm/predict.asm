; calc() = сума позначок тих переходів, які не виконалися
section .text
global calc

calc:
    mov rax, 0
    mov r9, -1
    cmp r9, 1
    jb .skip_a
    add rax, 1
.skip_a:
    cmp r9, 1
    jl .skip_b
    add rax, 10
.skip_b:
    cmp r9, 1
    ja .skip_c
    add rax, 100
.skip_c:
    cmp r9, 1
    jg .skip_d
    add rax, 1000
.skip_d:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
