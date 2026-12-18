; сума матриці n x n чисел int: по рядках і по стовпцях
.code

sum_rows PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер рядка
    mov r9, rcx                     ; адреса елемента
row:
    xor r10d, r10d
element:
    movsxd r11, dword ptr [r9]
    add rax, r11
    add r9, 4                       ; сусідній елемент рядка
    inc r10
    cmp r10, rdx
    jb element
    inc r8
    cmp r8, rdx
    jb row
    ret
sum_rows ENDP

sum_columns PROC
    xor eax, eax                    ; сума
    xor r8d, r8d                    ; номер стовпця
column:
    lea r9, [rcx+r8*4]              ; верхній елемент стовпця
    xor r10d, r10d
below:
    movsxd r11, dword ptr [r9]
    add rax, r11
    lea r9, [r9+rdx*4]              ; на цілий рядок нижче
    inc r10
    cmp r10, rdx
    jb below
    inc r8
    cmp r8, rdx
    jb column
    ret
sum_columns ENDP

END
