; функцію array_sum оголошено, але її модуль не передано лінкеру
extern array_sum

section .text
global calc
calc:
    sub rsp, 8
    call array_sum
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
