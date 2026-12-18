; тіло циклу довше, ніж дістає loop
section .text
global calc

calc:
    mov rax, 0
    mov rcx, 3
.body:
    times 50 add rax, 1000000       ; 6 байтів, разом 300
    loop .body                      ; помилка: loop переходить не далі 128 байтів
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
