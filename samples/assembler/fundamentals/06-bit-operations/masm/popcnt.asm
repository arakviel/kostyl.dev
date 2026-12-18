; те саме, що hamming: інструкція popcnt
.code

calc PROC
    mov rax, rcx
    xor rax, rdx
    popcnt rax, rax         ; кількість одиниць однією інструкцією
    ret
calc ENDP

END
