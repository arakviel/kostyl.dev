; calc(x) = thrower(x) + x; пролог описано для розмотування стека
EXTERN thrower:PROC

.code

calc PROC FRAME
    push rbx
    .pushreg rbx                ; записати: у стеку лежить старий RBX
    sub rsp, 32
    .allocstack 32              ; записати: RSP зменшено ще на 32
    .endprolog
    mov rbx, rcx
    call thrower
    add rax, rbx
    add rsp, 32
    pop rbx
    ret
calc ENDP

END
