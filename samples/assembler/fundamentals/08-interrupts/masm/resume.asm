; calc(a, b, c): a = 1 - ділення b / c, a = 2 - int3 і повернення b
.code

calc PROC
    mov rax, rdx                    ; rax = b
    mov r9, r8                      ; r9 = дільник
    cmp rcx, 2
    je trap_point
    cqo
fault_point::
    idiv r9                         ; виняток, якщо r9 = 0
    ret
trap_point::
    int 3
    ret
calc ENDP

fault_address PROC
    lea rax, [fault_point]          ; адреса інструкції idiv
    ret
fault_address ENDP

trap_address PROC
    lea rax, [trap_point]           ; адреса інструкції int 3
    ret
trap_address ENDP

END
