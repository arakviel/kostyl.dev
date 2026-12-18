; лише для лістингу: nasm -f elf64 -l jumps.lst jumps.asm
section .text
    jle far_away                    ; ціль далі ніж 127 байтів
    jle near_by                     ; ціль поруч
near_by:
    jmp rax                         ; адреса переходу в регістрі
    jmp [rax + rdi*8]               ; адреса переходу в пам'яті
    times 50 add rax, 1000000       ; 300 байтів коду
far_away:
    jmp near_by                     ; перехід назад
    ret
