; кількість позицій у rdx
section .text
global calc

calc:
    mov rax, rdi
    shl rax, rdx            ; помилка: дозволені лише число або cl
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
