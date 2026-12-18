; calc(a, b, c) = a + b + c + RATE + 3 + 4
RATE        equ 20                  ; стала: другий раз не визначається
%assign     step 3                  ; лічильник часу асемблювання: можна змінювати

%macro sum3 4                       ; макрос із чотирма параметрами
    mov %1, %2
    add %1, %3
    add %1, %4
%endmacro

section .text
global calc

calc:
    sum3 rax, rdi, rsi, rdx         ; замість рядка з'являться три інструкції
    add rax, RATE                   ; + 20
    add rax, step                   ; + 3
%assign     step step + 1
    add rax, step                   ; + 4
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
