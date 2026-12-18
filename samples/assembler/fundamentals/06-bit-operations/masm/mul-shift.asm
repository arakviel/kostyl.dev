; calc(a, b) = a * b зсувами та додаванням
.code

calc PROC
    mov r9, rcx             ; множене: щоразу подвоюється
    mov r10, rdx            ; множник: щоразу коротшає
    mov rax, 0              ; добуток
next:
    test r10, r10
    jz done                 ; у множнику не лишилося одиниць
    shr r10, 1              ; молодший біт множника в CF
    jnc skip                ; біт 0: нічого не додавати
    add rax, r9
skip:
    shl r9, 1               ; множене * 2
    jmp next
done:
    ret
calc ENDP

END
