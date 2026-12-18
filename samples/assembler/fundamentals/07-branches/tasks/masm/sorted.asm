; calc(items, count) = 1, якщо масив не спадає, інакше 0
.code

calc PROC
    mov rax, 1                      ; припускаємо, що впорядкований
    mov r8, 1                       ; i = 1
check:
    cmp r8, rdx
    jge finish
    mov r9, [rcx + r8*8 - 8]        ; items[i - 1]
    cmp r9, [rcx + r8*8]            ; порівняти з items[i]
    jg broken
    inc r8
    jmp check
broken:
    mov rax, 0
finish:
    ret
calc ENDP

END
