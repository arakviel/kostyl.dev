; параметр int займає лише молодші 32 біти регістра
.code

raw PROC
    mov rax, rcx                ; помилка: читаємо всі 64 біти
    ret
raw ENDP

calc PROC
    movsxd rax, ecx             ; правильно: молодші 32 біти зі знаком
    ret
calc ENDP

END
