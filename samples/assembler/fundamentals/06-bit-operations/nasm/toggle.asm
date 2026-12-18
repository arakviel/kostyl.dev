; calc(a, n) = a з інвертованим бітом n
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mov rcx, rsi            ; cl = номер біта
    mov r9, 1
    shl r9, cl              ; r9 = маска з однією одиницею
    xor rax, r9             ; перемкнути цей біт
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
