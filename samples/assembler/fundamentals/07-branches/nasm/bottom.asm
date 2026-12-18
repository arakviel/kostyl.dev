; calc(items, count): сума квадратів, перевірка внизу циклу
section .text
global calc

calc:
    mov rax, 0                      ; сума
    mov r8, 0                       ; i = 0
    jmp .check                      ; спершу перевірка: масив може бути порожнім
.body:
    mov r9, [rdi + r8*8]
    imul r9, r9
    add rax, r9
    inc r8
.check:
    cmp r8, rsi
    jl .body                        ; один перехід на ітерацію
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
