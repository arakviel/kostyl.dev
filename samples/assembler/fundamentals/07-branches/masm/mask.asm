; calc(text): замінює в рядку кожну цифру на зірочку
.code

calc PROC
check:
    mov al, [rcx]                   ; черговий символ
    test al, al
    jz finish
    cmp al, '0'
    jb next_char                    ; коди символів порівнюють без знака
    cmp al, '9'
    ja next_char
    mov byte ptr [rcx], '*'         ; записати просто в рядок викликача
next_char:
    inc rcx
    jmp check
finish:
    ret
calc ENDP

END
