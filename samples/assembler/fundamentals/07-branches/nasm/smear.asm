; calc(items, count): спроба зсунути масив праворуч копіюванням уперед
section .text
global calc

calc:
    mov rcx, rsi
    mov rsi, rdi                    ; джерело - items[0]
    add rdi, 8                      ; приймач - items[1]: блоки перекриваються
    cld
    rep movsq                       ; помилка: читає вже перезаписані елементи
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
