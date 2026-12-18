; сума й лічильник у пам'яті та в регістрах
.code

sum_memory PROC
    sub rsp, 24
    mov qword ptr [rsp], 0          ; сума
    mov qword ptr [rsp+8], 0        ; номер
again:
    mov rax, [rsp+8]
    mov r8, [rcx+rax*8]
    add [rsp], r8                   ; прочитати, додати, записати
    inc qword ptr [rsp+8]
    cmp [rsp+8], rdx
    jb again
    mov rax, [rsp]
    add rsp, 24
    ret
sum_memory ENDP

sum_register PROC
    xor eax, eax                    ; сума
    xor r9d, r9d                    ; номер
next:
    mov r8, [rcx+r9*8]
    add rax, r8
    inc r9
    cmp r9, rdx
    jb next
    ret
sum_register ENDP

END
