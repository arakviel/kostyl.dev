; calc(a, b, c) = 1, якщо з відрізків a, b, c можна скласти трикутник, інакше 0
section .text
global calc

calc:
    lea rax, [rdi + rsi]
    cmp rax, rdx
    setg r9b                        ; r9b = a + b > c
    lea rax, [rdi + rdx]
    cmp rax, rsi
    setg r10b                       ; r10b = a + c > b
    lea rax, [rsi + rdx]
    cmp rax, rdi
    setg r11b                       ; r11b = b + c > a
    and r9b, r10b                   ; усі три умови одразу
    and r9b, r11b
    movzx rax, r9b                  ; 0 або 1 у всьому rax
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
