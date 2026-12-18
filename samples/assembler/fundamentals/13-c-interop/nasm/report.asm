; calc(data, n): друкує кожен елемент масиву, повертає суму
default rel
extern printf

section .rodata
fmt: db "data[%lld] = %lld", 10, 0

section .text
global calc

calc:
    push rbx                    ; індекс
    push r12                    ; адреса масиву
    push r13                    ; кількість елементів
    push r14                    ; сума
    sub rsp, 8                  ; вирівнювання
    mov r12, rdi
    mov r13, rsi
    xor ebx, ebx
    xor r14d, r14d
.again:
    cmp rbx, r13
    jge .done
    add r14, [r12 + rbx*8]
    lea rdi, [fmt]
    mov rsi, rbx
    mov rdx, [r12 + rbx*8]
    xor eax, eax
    call printf wrt ..plt
    inc rbx
    jmp .again
.done:
    mov rax, r14
    add rsp, 8
    pop r14                     ; у зворотному порядку
    pop r13
    pop r12
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
