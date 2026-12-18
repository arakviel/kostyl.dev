; DivResult calc(a, b): 16 байтів результату повертають у RAX і RDX
section .text
global calc

calc:                           ; RDI = a, RSI = b
    mov rax, rdi
    cqo
    idiv rsi                    ; RAX = quot, RDX = rem: саме там, де чекає C++
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
