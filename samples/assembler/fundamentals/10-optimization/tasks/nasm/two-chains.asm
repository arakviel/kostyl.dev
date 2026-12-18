; два незалежні ланцюжки множень
default rel
section .text
global two_chains

two_chains:
    mov eax, 1
    mov r9d, 1
    mov r10d, 1
    mov r11d, 1
    mov r8d, 3                      ; множник
.again:
    imul rax, r8
    imul r9, r8
    imul rax, r8
    imul r9, r8
    dec rdi
    jnz .again
    imul rax, r9                    ; зібрати добуток в один регістр
    imul rax, r10
    imul rax, r11
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
