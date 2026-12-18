; calc(i) = numbers[i], а для номера поза масивом -1
default rel

section .data
numbers:    dd 10, 20, 30, 40, 50

section .text
global calc

calc:
    cmp rdi, 5
    jae .outside            ; без знака: i >= 5 або i від'ємне
    lea r8, [numbers]
    movsxd rax, dword [r8 + rdi*4]
    ret
.outside:
    mov rax, -1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
