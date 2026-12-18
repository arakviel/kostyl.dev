; те саме, що hamming: повторів стільки, скільки одиниць
.code

calc PROC
    mov r9, rcx
    xor r9, rdx             ; одиниці там, де біти різні
    mov rax, 0
    test r9, r9
    jz done                 ; числа однакові
next:
    inc rax                 ; є ще одна одиниця
    lea r10, [r9-1]         ; r10 = r9 - 1
    and r9, r10             ; прибрати наймолодшу одиницю
    jnz next                ; and уже встановив ZF
done:
    ret
calc ENDP

END
