; calc(row) = сума чотирьох елементів рядка таблиці, або 0 для неіснуючого рядка
default rel

section .data
table:      dd 10, 11, 12, 13
            dd 20, 21, 22, 23
            dd 30, 31, 32, 33

section .text
global calc

calc:
    cmp rdi, 3
    jae .outside
    imul rdi, rdi, 16           ; рядок: 4 елементи по 4 байти
    lea r8, [table]
    add r8, rdi                 ; r8 = адреса рядка
    mov eax, [r8]
    add eax, [r8 + 4]
    add eax, [r8 + 8]
    add eax, [r8 + 12]
    ret
.outside:
    mov rax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
