; calc(row, col) = table[row][col], у рядку 4 елементи
default rel

section .data
table:      dd 10, 11, 12, 13
            dd 20, 21, 22, 23
            dd 30, 31, 32, 33

section .text
global calc

calc:
    lea r8, [table]                 ; r8 = адреса початку таблиці
    lea rax, [rdi*4 + rsi]          ; rax = row*4 + col: номер елемента
    mov eax, [r8 + rax*4]           ; кожен елемент займає 4 байти
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
