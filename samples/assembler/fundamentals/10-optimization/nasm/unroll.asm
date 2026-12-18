; сума масиву: звичайний цикл, розгорнутий, із чотирма сумами
default rel
section .text
global sum_plain, sum_unrolled, sum_four

sum_plain:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
.again:
    add rax, [rdi+r8*8]
    inc r8
    cmp r8, rsi
    jb .again
    ret

sum_unrolled:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер
.four:
    add rax, [rdi+r8*8]
    add rax, [rdi+r8*8+8]
    add rax, [rdi+r8*8+16]
    add rax, [rdi+r8*8+24]
    add r8, 4
    cmp r8, rsi
    jb .four                        ; лише для кількості, кратної 4
    ret

sum_four:
    xor eax, eax                    ; чотири суми
    xor r9d, r9d
    xor r10d, r10d
    xor r11d, r11d
    xor r8d, r8d                    ; номер
.quad:
    add rax, [rdi+r8*8]
    add r9, [rdi+r8*8+8]
    add r10, [rdi+r8*8+16]
    add r11, [rdi+r8*8+24]
    add r8, 4
    cmp r8, rsi
    jb .quad
    add rax, r9
    add r10, r11
    add rax, r10
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
