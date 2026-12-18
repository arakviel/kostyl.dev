; сума матриці n x n чисел int: по рядках і по стовпцях
default rel
section .text
global sum_rows, sum_columns

sum_rows:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер рядка
    mov r9, rdi                     ; адреса елемента
.row:
    xor r10d, r10d
.element:
    movsxd r11, dword [r9]
    add rax, r11
    add r9, 4                       ; сусідній елемент рядка
    inc r10
    cmp r10, rsi
    jb .element
    inc r8
    cmp r8, rsi
    jb .row
    ret

sum_columns:
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер стовпця
.column:
    lea r9, [rdi+r8*4]              ; верхній елемент стовпця
    xor r10d, r10d
.below:
    movsxd r11, dword [r9]
    add rax, r11
    lea r9, [r9+rsi*4]              ; на цілий рядок нижче
    inc r10
    cmp r10, rsi
    jb .below
    inc r8
    cmp r8, rsi
    jb .column
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
