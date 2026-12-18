; calc(a, b, c) = a + b + bonus
default rel

extern bonus                        ; змінна визначена в main.cpp

section .text
global calc
global twice

calc:
    mov rax, rdi                    ; rax = a
    add rax, rsi                    ; rax = a + b
    jmp .done                       ; перейти до мітки .done
    add rax, rax                    ; ця інструкція не виконується
.done:
    add rax, [bonus]                ; + 1000
    ret

twice:                              ; друга функція в тому самому файлі
    mov rax, rdi
    add rax, rax
    jmp .done                       ; своя мітка .done, локальна для twice
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
