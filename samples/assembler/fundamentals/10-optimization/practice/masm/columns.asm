; суми стовпців матриці: обхід по рядках
.code

calc PROC
    xor r9d, r9d                    ; номер стовпця
clear:
    mov qword ptr [r8+r9*8], 0      ; out[c] = 0
    inc r9
    cmp r9, rdx
    jb clear
    mov r10, rdx                    ; скільки рядків лишилося
row:
    xor r9d, r9d
element:
    mov rax, [rcx]
    add [r8+r9*8], rax              ; out[c] += поточний елемент
    add rcx, 8                      ; пам'ять читається підряд
    inc r9
    cmp r9, rdx
    jb element
    dec r10
    jnz row
    ret
calc ENDP

END
