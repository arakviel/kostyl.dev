; calc(text, length) = 1, якщо текст читається однаково з обох боків
section .text
global calc

calc:
    mov r8, 0                       ; лівий номер
    mov r9, rsi
    dec r9                          ; правий номер
.check:
    cmp r8, r9
    jge .matched                    ; усі пари збіглися
    mov al, [rdi + r8]
    cmp al, [rdi + r9]
    jne .differs
    inc r8
    dec r9
    jmp .check
.matched:
    mov rax, 1
    ret
.differs:
    mov rax, 0
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
