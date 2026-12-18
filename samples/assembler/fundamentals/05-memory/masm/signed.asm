; calc(a, b): десятки = (a > b зі знаком), одиниці = (a > b без знака)
.code

calc PROC
    mov rax, 0
    cmp rcx, rdx
    jle check_above         ; зі знаком a <= b
    add rax, 10
check_above:
    cmp rcx, rdx            ; add змінив прапорці, тому порівнюємо знову
    jbe done                ; без знака a <= b
    add rax, 1
done:
    ret
calc ENDP

END
