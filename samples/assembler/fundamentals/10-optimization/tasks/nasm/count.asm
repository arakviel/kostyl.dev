; кількість елементів >= limit без переходу за даними
default rel
section .text
global calc

calc:
    xor eax, eax                    ; кількість
    xor r9d, r9d                    ; номер
.again:
    cmp [rdi+r9*4], edx             ; CF = 1, якщо елемент менший (без знака)
    cmc                             ; тепер CF = 1, якщо не менший
    adc rax, 0
    inc r9
    cmp r9, rsi
    jb .again
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
