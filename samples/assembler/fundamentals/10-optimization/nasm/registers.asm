; сума й лічильник у пам'яті та в регістрах
default rel
section .text
global sum_memory, sum_register

sum_memory:
    sub rsp, 24
    mov qword [rsp], 0              ; сума
    mov qword [rsp+8], 0            ; номер
.again:
    mov rax, [rsp+8]
    mov r8, [rdi+rax*8]
    add [rsp], r8                   ; прочитати, додати, записати
    inc qword [rsp+8]
    cmp [rsp+8], rsi
    jb .again
    mov rax, [rsp]
    add rsp, 24
    ret

sum_register:
    xor eax, eax                    ; сума
    xor r9d, r9d                    ; номер
.next:
    mov r8, [rdi+r9*8]
    add rax, r8
    inc r9
    cmp r9, rsi
    jb .next
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
