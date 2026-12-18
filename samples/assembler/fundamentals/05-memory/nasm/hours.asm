; calc(h, open, close) = 1, якщо open <= h і h < close, інакше 0
section .text
global calc

calc:
    mov rax, 0              ; відповідь за замовчуванням
    cmp rdi, rsi
    jl .closed              ; перша умова не виконана
    cmp rdi, rdx
    jge .closed             ; друга умова не виконана
    mov rax, 1              ; виконані обидві
.closed:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
