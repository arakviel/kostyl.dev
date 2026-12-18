; calc(items, count) = 1, якщо масив не спадає, інакше 0
section .text
global calc

calc:
    mov rax, 1                      ; припускаємо, що впорядкований
    mov r8, 1                       ; i = 1
.check:
    cmp r8, rsi
    jge .finish
    mov r9, [rdi + r8*8 - 8]        ; items[i - 1]
    cmp r9, [rdi + r8*8]            ; порівняти з items[i]
    jg .broken
    inc r8
    jmp .check
.broken:
    mov rax, 0
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
