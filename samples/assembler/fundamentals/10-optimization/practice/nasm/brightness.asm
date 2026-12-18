; обмежити кожен елемент діапазоном 0..255 без переходів за даними
default rel
section .text
global calc

calc:
    xor r8d, r8d                    ; номер
    mov r10d, 255
    xor r11d, r11d                  ; нуль для cmov
    jmp .check
.again:
    mov eax, [rdi+r8*4]
    cmp eax, r10d
    cmovg eax, r10d                 ; більше 255 -> 255
    cmp eax, r11d
    cmovl eax, r11d                 ; менше 0 -> 0
    mov [rdi+r8*4], eax
    inc r8
.check:
    cmp r8, rsi
    jb .again
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
