; calc(a, b, c) = старші 64 біти добутку a*b без знака
section .text
global calc

calc:
    mov rax, rdi            ; rax = a
    mul rsi                 ; rdx:rax = rax * rsi
    mov rax, rdx            ; повертаємо старшу половину
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
