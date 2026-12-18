; calc(a, b, c) = остача від a / b; якщо b = 0, повертає 0
.code

calc PROC
    mov rax, rcx            ; rax = ділене a
    mov r9, rdx             ; r9 = дільник b: cqo перезапише rdx
    cmp r9, 0
    je div_zero
    cqo                     ; rdx:rax = a зі знаком
    idiv r9                 ; rax = частка, rdx = остача
    mov rax, rdx            ; остача замість частки
    ret
div_zero:
    mov rax, 0
    ret
calc ENDP

END
