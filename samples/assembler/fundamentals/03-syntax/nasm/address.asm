; calc(a) = numbers[0] + numbers[1] + numbers[2], де перші два записує сама функція
default rel

section .data
numbers:    dd 10, 20, 30, 40

section .text
global calc

calc:
    lea rax, [numbers]              ; rax = адреса першого елемента
    mov [rax], edi                  ; numbers[0] = a: розмір задає регістр EDI
    mov dword [rax + 4], 7          ; numbers[1] = 7: регістра немає, потрібен dword
    mov edx, [rax]                  ; edx = numbers[0]
    add edx, [rax + 4]              ; + numbers[1]
    add edx, [rax + 8]              ; + numbers[2]
    mov eax, edx                    ; результат
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
