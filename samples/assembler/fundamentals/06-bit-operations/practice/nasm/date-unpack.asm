; calc(дата FAT) = рік*10000 + місяць*100 + день
section .text
global calc

calc:
    mov rax, rdi
    mov r9, rax
    and r9, 0x1F            ; біти 0-4: день
    mov r10, rax
    shr r10, 5
    and r10, 0x0F           ; біти 5-8: місяць
    shr rax, 9              ; біти 9-15: рік від 1980
    add rax, 1980
    imul rax, rax, 10000
    imul r10, r10, 100
    add rax, r10
    add rax, r9
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
