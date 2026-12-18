; calc(items, count, value): записує value в count елементів long long
section .text
global calc

calc:
    mov rax, rdx                    ; rax = що писати
    mov rcx, rsi                    ; rcx = скільки разів
    cld                             ; DF = 0: адреси зростають
    rep stosq                       ; [rdi] = rax, rdi += 8, rcx -= 1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
