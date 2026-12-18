; calc() = numbers[1] + numbers[3]
default rel

section .data
numbers:    dd 10, 20, 30, 40

section .text
global calc

calc:
    mov eax, [numbers + 4]          ; другий елемент: зміщення 4 байти
    add eax, [numbers + 12]         ; четвертий елемент: зміщення 12 байтів
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
