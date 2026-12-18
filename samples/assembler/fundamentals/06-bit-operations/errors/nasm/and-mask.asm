; маска з 32 одиниць не вміщується в константу and
section .text
global calc

calc:
    mov rax, 0x10000000005  ; біт 40 і число 5
    and rax, 0xFFFFFFFF     ; хотіли лишити молодші 32 біти
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
