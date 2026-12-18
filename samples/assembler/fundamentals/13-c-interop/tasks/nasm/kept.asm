; volatile.asm без помилки: a лежить у RBX і переживає printf
default rel
extern printf

section .rodata
fmt: db "a = %lld", 10, 0

section .text
global calc

calc:
    push rbx                    ; старе значення RBX належить тому, хто викликав
    mov rbx, rdi
    mov rsi, rdi
    lea rdi, [fmt]
    xor eax, eax
    call printf wrt ..plt
    mov rax, rbx
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
