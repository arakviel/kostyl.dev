; навмисна помилка: AL = 0, хоча аргумент лежить у XMM0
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
    xor eax, eax                ; AL = 0: printf не шукатиме аргументів у XMM
    call printf wrt ..plt
    mov rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
