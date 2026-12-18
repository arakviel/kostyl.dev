; читання порту 60h (клавіатура) прямо з програми користувача
section .text
global calc

calc:
    in al, 0x60             ; у кільці 3 ця інструкція заборонена
    movzx eax, al
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
