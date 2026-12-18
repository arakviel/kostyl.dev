; calc(items, count): сортування бульбашкою за зростанням, повертає кількість обмінів
section .text
global calc

calc:
    mov rax, 0                      ; кількість обмінів
    mov r8, rsi
    dec r8                          ; r8 = скільки пар порівняти за прохід
.outer:
    cmp r8, 0
    jle .finish                     ; пар не лишилося
    mov r9, 0                       ; i = 0
.inner:
    cmp r9, r8
    jge .end_pass
    mov r10, [rdi + r9*8]           ; items[i]
    mov r11, [rdi + r9*8 + 8]       ; items[i + 1]
    cmp r10, r11
    jle .keep                       ; уже за зростанням
    mov [rdi + r9*8], r11
    mov [rdi + r9*8 + 8], r10
    inc rax
.keep:
    inc r9
    jmp .inner
.end_pass:
    dec r8                          ; найбільший уже в кінці
    jmp .outer
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
