; ПОМИЛКА: switch_context не зберігає RBX.
; calc(a, b, c): перемикається на другий стек і назад. Повертає значення RBX,
; яке перед перемиканням було 0x1111, а на другому стеку змінилося на 0x2222.
section .bss
align 16
stack_b: resb 4096
stack_b_top:
ctx_a:   resq 1                     ; збережений RSP першого стека
ctx_b:   resq 1                     ; збережений RSP другого стека

section .text
global calc

calc:
    push rbx
    lea rax, [rel stack_b_top]
    lea rdx, [rel b_entry]
    mov qword [rax - 8], 0          ; «адреса повернення» для b_entry
    mov [rax - 16], rdx             ; її зніме ret у switch_context
    sub rax, 56                     ; під нею п'ять нульових регістрів
    mov [rel ctx_b], rax
    mov rbx, 0x1111
    lea rdi, [rel ctx_a]
    lea rsi, [rel ctx_b]
    call switch_context             ; керування переходить до b_entry
    mov rax, rbx                    ; повернулися: RBX відновлено зі стека
    pop rbx
    ret

b_entry:
    mov rbx, 0x2222
    lea rdi, [rel ctx_b]
    lea rsi, [rel ctx_a]
    call switch_context             ; назад до calc
    ud2                             ; сюди керування не повертається

switch_context:
    push rbp
    push r12
    push r13
    push r14
    push r15
    mov [rdi], rsp
    mov rsp, [rsi]
    pop r15
    pop r14
    pop r13
    pop r12
    pop rbp
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
