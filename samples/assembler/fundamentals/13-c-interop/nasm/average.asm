; calc(a, b, c): друкує середнє значення, повертає суму
default rel
extern printf

section .rodata
fmt:   db "average = %.3f", 10, 0
three: dq 3.0

section .text
global calc

calc:
    push rbx
    mov rbx, rdi
    add rbx, rsi
    add rbx, rdx                ; сума
    cvtsi2sd xmm0, rbx
    divsd xmm0, [three]         ; 1-й дійсний аргумент: XMM0
    lea rdi, [fmt]
    mov eax, 1                  ; AL = кількість зайнятих регістрів XMM
    call printf wrt ..plt
    mov rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
