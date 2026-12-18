; MinMax calc(a, b, c)
.code

calc PROC                       ; RCX = адреса результату, RDX = a, R8 = b, R9 = c
    mov rax, rdx                ; min = a
    mov r10, rdx                ; max = a
    cmp r8, rax
    cmovl rax, r8
    cmp r9, rax
    cmovl rax, r9
    cmp r8, r10
    cmovg r10, r8
    cmp r9, r10
    cmovg r10, r9
    mov [rcx], rax
    mov [rcx+8], r10
    mov rax, rcx
    ret
calc ENDP

END
