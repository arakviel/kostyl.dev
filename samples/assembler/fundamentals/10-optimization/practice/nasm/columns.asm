; суми стовпців матриці: обхід по рядках
default rel
section .text
global calc

calc:
    xor r9d, r9d                    ; номер стовпця
.clear:
    mov qword [rdx+r9*8], 0         ; out[c] = 0
    inc r9
    cmp r9, rsi
    jb .clear
    mov r10, rsi                    ; скільки рядків лишилося
.row:
    xor r9d, r9d
.element:
    mov rax, [rdi]
    add [rdx+r9*8], rax             ; out[c] += поточний елемент
    add rdi, 8                      ; пам'ять читається підряд
    inc r9
    cmp r9, rsi
    jb .element
    dec r10
    jnz .row
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
