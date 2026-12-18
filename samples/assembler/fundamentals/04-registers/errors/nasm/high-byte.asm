; AH разом із регістром R8B
section .text
global calc

calc:
    mov ah, r8b             ; помилка: AH не поєднується з R8B
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
