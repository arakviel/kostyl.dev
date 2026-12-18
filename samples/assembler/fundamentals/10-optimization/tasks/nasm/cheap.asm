; a*10 + b/8 + c%16 без mul і div
default rel
section .text
global calc

calc:
    lea rax, [rdi+rdi*4]            ; a * 5
    add rax, rax                    ; a * 10
    shr rsi, 3                      ; b / 8 без знака
    add rax, rsi
    and edx, 15                     ; c % 16 без знака
    add rax, rdx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
