; чотири способи обнулити rax; результат завжди 0
.code

calc PROC
    mov rax, 0
    mov eax, 0
    xor rax, rax
    xor eax, eax
    ret
calc ENDP

END
