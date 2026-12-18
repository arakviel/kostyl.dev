; calc(f, x) = f(f(x))
.code

calc PROC                       ; RCX = адреса функції, RDX = x
    push rbx
    sub rsp, 32
    mov rbx, rcx                ; адреса потрібна ще раз після виклику
    mov rcx, rdx
    call rbx                    ; f(x)
    mov rcx, rax
    call rbx                    ; f(f(x))
    add rsp, 32
    pop rbx
    ret
calc ENDP

END
