; calc(items, count): спроба зсунути масив праворуч копіюванням уперед
.code

calc PROC
    mov r10, rsi
    mov r11, rdi
    mov rsi, rcx                    ; джерело - items[0]
    lea rdi, [rcx + 8]              ; приймач - items[1]: блоки перекриваються
    mov rcx, rdx
    cld
    rep movsq                       ; помилка: читає вже перезаписані елементи
    mov rsi, r10
    mov rdi, r11
    ret
calc ENDP

END
