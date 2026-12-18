; calc(items, count, value): записує value в count елементів long long
.code

calc PROC
    mov r10, rdi                    ; у Windows rdi треба зберегти
    mov rdi, rcx                    ; rdi = куди писати
    mov rax, r8                     ; rax = що писати
    mov rcx, rdx                    ; rcx = скільки разів
    cld                             ; DF = 0: адреси зростають
    rep stosq                       ; [rdi] = rax, rdi += 8, rcx -= 1
    mov rdi, r10
    ret
calc ENDP

END
