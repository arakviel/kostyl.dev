; calc() = total + total: значення прямо та через адресу
default rel

section .data
total:  dq 5000000000

section .text
global calc

calc:
    mov rax, [total]        ; rax = вміст total
    lea rdx, [total]        ; rdx = адреса total
    add rax, [rdx]          ; той самий вміст, прочитаний за адресою
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
