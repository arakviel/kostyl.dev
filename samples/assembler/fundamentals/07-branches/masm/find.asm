; calc(items, count, key) = номер першого елемента, рівного key, або -1
.code

calc PROC
    mov rax, 0                      ; i = 0
check:
    cmp rax, rdx
    jge missing                     ; елементи скінчилися
    cmp [rcx + rax*8], r8
    je finish                       ; break: у rax номер знайденого елемента
    inc rax
    jmp check
missing:
    mov rax, -1
finish:
    ret
calc ENDP

END
