; calc(h, open, close) = 1, якщо open <= h і h < close, інакше 0
.code

calc PROC
    mov rax, 0              ; відповідь за замовчуванням
    cmp rcx, rdx
    jl closed               ; перша умова не виконана
    cmp rcx, r8
    jge closed              ; друга умова не виконана
    mov rax, 1              ; виконані обидві
closed:
    ret
calc ENDP

END
