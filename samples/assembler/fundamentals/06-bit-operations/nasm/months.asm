; calc(a, b) = за скільки місяців по a гривень накопичиться не менше b, a > 0
section .text
global calc

calc:
    mov rax, 0              ; місяців
    mov r9, 0               ; накопичено
.next:
    cmp r9, rsi             ; накопичено >= b?
    jge .done               ; так: вийти (числа зі знаком)
    add r9, rdi             ; ще один внесок
    inc rax
    jmp .next               ; назад до перевірки
.done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
