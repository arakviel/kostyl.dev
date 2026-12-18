; ПОМИЛКА: switch_context не зберігає RBX.
; calc(a, b, c): перемикається на другий стек і назад. Повертає значення RBX,
; яке перед перемиканням було 0x1111, а на другому стеку змінилося на 0x2222.
; Для стислості switch_context тут без xmm6-xmm15.
.data?
align 16
stack_b  BYTE 4096 DUP (?)
stack_b_top LABEL BYTE
ctx_a    QWORD ?                    ; збережений RSP першого стека
ctx_b    QWORD ?                    ; збережений RSP другого стека

.code

calc PROC
    push rbx
    lea rax, stack_b_top
    lea rdx, b_entry
    mov qword ptr [rax - 8], 0      ; «адреса повернення» для b_entry
    mov [rax - 16], rdx             ; її зніме ret у switch_context
    sub rax, 72                     ; під нею сім нульових регістрів
    mov ctx_b, rax
    mov rbx, 1111h
    lea rcx, ctx_a
    lea rdx, ctx_b
    call switch_context             ; керування переходить до b_entry
    mov rax, rbx                    ; повернулися: RBX відновлено зі стека
    pop rbx
    ret
calc ENDP

b_entry PROC
    mov rbx, 2222h
    lea rcx, ctx_b
    lea rdx, ctx_a
    call switch_context             ; назад до calc
    ud2                             ; сюди керування не повертається
b_entry ENDP

switch_context PROC
    push rbp
    push rdi
    push rsi
    push r12
    push r13
    push r14
    push r15
    mov [rcx], rsp
    mov rsp, [rdx]
    pop r15
    pop r14
    pop r13
    pop r12
    pop rsi
    pop rdi
    pop rbp
    ret
switch_context ENDP

END
