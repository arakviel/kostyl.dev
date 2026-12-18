; calc(items, count, key) = номер першого елемента, рівного key, або -1
section .text
global calc

calc:
    mov rax, 0                      ; i = 0
.check:
    cmp rax, rsi
    jge .missing                    ; елементи скінчилися
    cmp [rdi + rax*8], rdx
    je .finish                      ; break: у rax номер знайденого елемента
    inc rax
    jmp .check
.missing:
    mov rax, -1
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
