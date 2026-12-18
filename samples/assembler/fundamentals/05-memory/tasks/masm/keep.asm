; calc(x) = probe(x) + x: x зберігається в RBX через виклик
EXTERN probe:PROC

.code

calc PROC
    push rbx                ; RBX треба повернути; заодно стек вирівняно
    sub rsp, 32             ; тіньовий простір
    mov rbx, rcx            ; probe може змінити RCX
    call probe
    add rax, rbx
    add rsp, 32
    pop rbx
    ret
calc ENDP

END
