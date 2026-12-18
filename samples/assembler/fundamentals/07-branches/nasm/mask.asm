; calc(text): замінює в рядку кожну цифру на зірочку
section .text
global calc

calc:
.check:
    mov al, [rdi]                   ; черговий символ
    test al, al
    jz .finish
    cmp al, '0'
    jb .next_char                   ; коди символів порівнюють без знака
    cmp al, '9'
    ja .next_char
    mov byte [rdi], '*'             ; записати просто в рядок викликача
.next_char:
    inc rdi
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
