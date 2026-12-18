; calc(a1, ..., a8): вісім параметрів як цифри одного десяткового числа
.code

calc PROC
    mov rax, rcx                ; a1: RCX
    imul rax, rax, 10
    add rax, rdx                ; a2: RDX
    imul rax, rax, 10
    add rax, r8                 ; a3: R8
    imul rax, rax, 10
    add rax, r9                 ; a4: R9
    imul rax, rax, 10
    add rax, [rsp+40]           ; a5: стек, над тіньовим простором
    imul rax, rax, 10
    add rax, [rsp+48]           ; a6
    imul rax, rax, 10
    add rax, [rsp+56]           ; a7
    imul rax, rax, 10
    add rax, [rsp+64]           ; a8
    ret
calc ENDP

END
