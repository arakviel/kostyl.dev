; XOR усіх елементів, розгортання в чотири рази
default rel
section .text
global calc

calc:
    xor eax, eax
    xor r8d, r8d                    ; номер
    mov r9, rsi
    and r9, -4
    jmp .check4
.four:
    xor rax, [rdi+r8*8]
    xor rax, [rdi+r8*8+8]
    xor rax, [rdi+r8*8+16]
    xor rax, [rdi+r8*8+24]
    add r8, 4
.check4:
    cmp r8, r9
    jb .four
    jmp .check1
.one:
    xor rax, [rdi+r8*8]
    inc r8
.check1:
    cmp r8, rsi
    jb .one
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
