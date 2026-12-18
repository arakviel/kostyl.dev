; calc(права, маска) = 2, якщо є всі біти маски; 1, якщо частина; 0, якщо жодного
section .text
global calc

calc:
    mov rax, rdi
    and rax, rsi            ; лишити тільки потрібні біти
    cmp rax, rsi            ; лишилися всі?
    je .all
    test rdi, rsi           ; є хоч один спільний біт?
    jnz .some
    mov rax, 0              ; жодного
    ret
.all:
    mov rax, 2              ; є всі потрібні
    ret
.some:
    mov rax, 1              ; є лише частина
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
