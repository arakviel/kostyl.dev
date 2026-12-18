; calc(a, b): десятки = (a > b зі знаком), одиниці = (a > b без знака)
section .text
global calc

calc:
    mov rax, 0
    cmp rdi, rsi
    jle .check_above        ; зі знаком a <= b
    add rax, 10
.check_above:
    cmp rdi, rsi            ; add змінив прапорці, тому порівнюємо знову
    jbe .done               ; без знака a <= b
    add rax, 1
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
