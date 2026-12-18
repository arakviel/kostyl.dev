; calc(data, n): друкує кожен елемент масиву, повертає суму
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt BYTE "data[%lld] = %lld", 10, 0

.code

calc PROC
    push rbx                    ; індекс
    push r12                    ; адреса масиву
    push r13                    ; кількість елементів
    push r14                    ; сума
    sub rsp, 40                 ; тіньовий простір і вирівнювання
    mov r12, rcx
    mov r13, rdx
    xor ebx, ebx
    xor r14d, r14d
again:
    cmp rbx, r13
    jge done
    add r14, [r12 + rbx*8]
    lea rcx, [fmt]
    mov rdx, rbx
    mov r8, [r12 + rbx*8]
    call printf
    inc rbx
    jmp again
done:
    mov rax, r14
    add rsp, 40
    pop r14                     ; у зворотному порядку
    pop r13
    pop r12
    pop rbx
    ret
calc ENDP

END
