; перший елемент + останній + bonus: RDI = адреса, RSI = кількість
default rel

section .data
bonus: dq 100

section .text
global calc
calc:
    mov rax, [rdi]              ; перший елемент
    add rax, [rdi+rsi*8-8]      ; останній: адреса + кількість*8 - 8
    add rax, [bonus]            ; значення змінної
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
