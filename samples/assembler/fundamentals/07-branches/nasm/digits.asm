; calc(text) = кількість цифр у рядку, що закінчується нулем
section .text
global calc

calc:
    mov rax, 0                      ; лічильник
.check:
    movzx r8d, byte [rdi]           ; черговий символ
    test r8d, r8d
    jz .finish                      ; нульовий байт - кінець рядка
    sub r8d, '0'                    ; '0'..'9' -> 0..9
    cmp r8d, 9
    ja .next_char                   ; без знака більше 9: не цифра
    inc rax
.next_char:
    inc rdi
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
