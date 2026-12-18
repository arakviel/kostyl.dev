; calc(a, n) = a з інвертованим бітом n
.code

calc PROC
    mov rax, rcx            ; rax = a
    mov rcx, rdx            ; cl = номер біта
    mov r9, 1
    shl r9, cl              ; r9 = маска з однією одиницею
    xor rax, r9             ; перемкнути цей біт
    ret
calc ENDP

END
