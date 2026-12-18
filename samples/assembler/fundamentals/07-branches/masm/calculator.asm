; calc(op, x, y): 0 - x+y, 1 - x-y, 2 - x*y, 4 - 2*(x+y), інше - -1
.code

calc PROC
    cmp rcx, 4
    ja other                        ; без знака: відсіює і від'ємні op
    lea rax, table                  ; rax = адреса таблиці
    jmp qword ptr [rax + rcx*8]
op_add:
    lea rax, [rdx + r8]
    ret
op_sub:
    mov rax, rdx
    sub rax, r8
    ret
op_mul:
    mov rax, rdx
    imul rax, r8
    ret
op_double:
    lea rax, [rdx + r8]
    add rax, rax
    ret
other:
    mov rax, -1
    ret

table QWORD op_add, op_sub, op_mul, other, op_double
calc ENDP

END
