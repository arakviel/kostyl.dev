; calc(a, b, c) = a + b - c, а також друкує вираз функцією printf
default rel
extern printf

section .rodata
fmt: db "%lld + %lld - %lld = %lld", 10, 0

section .text
global calc

calc:
    push rbx                    ; RBX переживе виклик; заодно стек вирівняно
    mov rbx, rdi
    add rbx, rsi
    sub rbx, rdx                ; результат
    mov r8, rbx                 ; 5-й аргумент
    mov rcx, rdx                ; 4-й: c
    mov rdx, rsi                ; 3-й: b
    mov rsi, rdi                ; 2-й: a
    lea rdi, [fmt]              ; 1-й: рядок формату
    xor eax, eax                ; жодного аргументу в регістрах XMM
    call printf wrt ..plt
    mov rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
