; calc(a, b, c) = a + b - c для виклику з C#
section .text
global calc

calc:
    mov rax, rdi
    add rax, rsi
    sub rax, rdx
    ret

%ifidn __OUTPUT_FORMAT__, elf64
section .note.GNU-stack noalloc noexec nowrite progbits
%endif
