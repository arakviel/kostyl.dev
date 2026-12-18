; calc(a, b) = скільки разів подвоїти a, щоб стало більше за b; a > 0
.code

calc PROC
    mov rax, 0              ; кількість подвоєнь
    mov r9, rcx
next:
    cmp r9, rdx
    jg done                 ; уже більше за b
    add r9, r9              ; подвоїти
    inc rax
    jmp next
done:
    ret
calc ENDP

END
