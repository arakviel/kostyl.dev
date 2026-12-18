; логічна помилка: після гілки then немає jmp
section .text
global calc

calc:
    cmp rdi, rsi
    jg .long_trip
    mov rax, rdi
    imul rax, rdx           ; гілка then
.long_trip:                 ; виконання «провалюється» в гілку else
    mov rax, rdi
    sub rax, rsi
    add rax, rax
    add rax, rsi
    imul rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
