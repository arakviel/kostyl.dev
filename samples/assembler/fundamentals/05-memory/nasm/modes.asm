; calc(i): одна сума, шість режимів адресації
default rel

section .data
numbers:    dd 10, 20, 30, 40, 50

section .text
global calc

calc:
    mov eax, 5                      ; безпосередній: число записане в інструкції
    mov r9d, eax                    ; регістровий: копія з регістра
    add eax, [numbers]              ; прямий: адреса за іменем, +10
    lea r8, [numbers]               ; r8 = адреса початку масиву
    add eax, [r8]                   ; непрямий: адреса в регістрі, +10
    add eax, [r8 + 8]               ; база і зміщення: третій елемент, +30
    add eax, [r8 + rdi*4]           ; база та індекс із масштабом: numbers[i]
    add eax, [r8 + rdi*4 + 4]       ; те саме і зміщення: numbers[i + 1]
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
