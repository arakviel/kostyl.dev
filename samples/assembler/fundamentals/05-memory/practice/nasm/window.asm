; calc(i) = 4 байти з позиції i як число без знака, або -1
default rel

section .data
octets:     db 1, 2, 3, 4, 5, 6, 7, 8

section .text
global calc

calc:
    cmp rdi, 4
    ja .outside             ; дозволені позиції 0..4
    lea r8, [octets]
    mov eax, [r8 + rdi]     ; little-endian: перший байт молодший
    ret
.outside:
    mov rax, -1
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
