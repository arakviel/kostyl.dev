; calc(a, b, c) = (a + b) * c / 10 у 32-бітних регістрах
section .text
global calc

calc:
    mov r8d, edx            ; r8d = c: cdq перезапише edx
    mov eax, edi            ; eax = a
    add eax, esi            ; eax = a + b
    imul eax, r8d           ; eax = (a + b) * c
    cdq                     ; edx:eax = eax зі знаком
    mov r9d, 10
    idiv r9d                ; eax = частка
    movsxd rax, eax         ; результат функції має 64 біти
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
