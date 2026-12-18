; завдання на передбачення значень RAX і CF
section .text
global calc

calc:
    mov rax, rdi
    shl al, 1
    sar al, 2
    rol al, 4
    xor al, 0x0F
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
