; calc(target, source, count): копіює count елементів long long
.code

calc PROC
    mov r10, rsi                    ; rsi та rdi у Windows треба зберегти
    mov r11, rdi
    mov rdi, rcx                    ; rdi = приймач
    mov rsi, rdx                    ; rsi = джерело
    mov rcx, r8                     ; rcx = кількість
    cld
    rep movsq                       ; [rdi] = [rsi], обидві адреси += 8
    mov rsi, r10
    mov rdi, r11
    ret
calc ENDP

END
