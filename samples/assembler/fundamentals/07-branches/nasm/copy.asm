; calc(target, source, count): копіює count елементів long long
section .text
global calc

calc:
    mov rcx, rdx                    ; rdi та rsi вже на місці, лишилася кількість
    cld
    rep movsq                       ; [rdi] = [rsi], обидві адреси += 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
