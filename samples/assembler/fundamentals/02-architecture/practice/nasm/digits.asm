; calc(a, b, c): сума двох цифр, заданих їхніми кодами ASCII
section .text
global calc

calc:
    mov rax, rdi        ; rax = код першої цифри
    sub rax, 48         ; rax = значення першої цифри
    add rax, rsi        ; + код другої цифри
    sub rax, 48         ; - код символу 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
