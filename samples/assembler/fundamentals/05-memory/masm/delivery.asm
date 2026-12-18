; calc(sum, limit, fee): якщо sum < limit, додати доставку fee
.code

calc PROC
    mov rax, rcx            ; rax = sum
    cmp rcx, rdx            ; порівняти sum і limit
    jge done                ; sum >= limit: доставка безкоштовна
    add rax, r8             ; виконується лише коли sum < limit
done:
    ret
calc ENDP

END
