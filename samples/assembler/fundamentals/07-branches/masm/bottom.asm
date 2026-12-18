; calc(items, count): сума квадратів, перевірка внизу циклу
.code

calc PROC
    mov rax, 0                      ; сума
    mov r8, 0                       ; i = 0
    jmp check                       ; спершу перевірка: масив може бути порожнім
body:
    mov r9, [rcx + r8*8]
    imul r9, r9
    add rax, r9
    inc r8
check:
    cmp r8, rdx
    jl body                         ; один перехід на ітерацію
    ret
calc ENDP

END
