; параметр int займає лише молодші 32 біти регістра
section .text
global raw
global calc

raw:
    mov rax, rdi                ; помилка: читаємо всі 64 біти
    ret

calc:
    movsxd rax, edi             ; правильно: молодші 32 біти зі знаком
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
