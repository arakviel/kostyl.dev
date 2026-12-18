; calc(items, count): зсуває count елементів на одну позицію праворуч
.code

calc PROC
    mov r10, rsi
    mov r11, rdi
    lea rsi, [rcx + rdx*8 - 8]      ; останній елемент джерела
    lea rdi, [rcx + rdx*8]          ; на 8 байтів далі
    mov rcx, rdx
    std                             ; DF = 1: адреси спадають
    rep movsq
    cld                             ; повернути DF = 0 до виходу з функції
    mov rsi, r10
    mov rdi, r11
    ret
calc ENDP

END
