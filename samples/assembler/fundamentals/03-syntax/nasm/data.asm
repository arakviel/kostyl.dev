; calc() = greeting_len + numbers_size + table_size
default rel

section .data
flags:        db 1, 0, 1, 1         ; чотири байти поспіль
numbers:      dd 10, 20, 30, 40     ; масив із чотирьох dword
numbers_size  equ $ - numbers       ; скільки байтів від numbers до цього місця
greeting:     db "Hello", 0         ; рядок із нулем у кінці
greeting_len  equ $ - greeting      ; довжина в байтах разом із нулем
filled:       times 5 dw 0xFF       ; п'ять слів зі значенням 0xFF

section .bss
table:        resd 20               ; 20 подвійних слів без значень
table_size    equ $ - table

section .text
global calc

calc:
    mov rax, greeting_len           ; 6
    add rax, numbers_size           ; + 16
    add rax, table_size             ; + 80
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
