; calc(права, маска) = 2, якщо є всі біти маски; 1, якщо частина; 0, якщо жодного
.code

calc PROC
    mov rax, rcx
    and rax, rdx            ; лишити тільки потрібні біти
    cmp rax, rdx            ; лишилися всі?
    je all
    test rcx, rdx           ; є хоч один спільний біт?
    jnz some
    mov rax, 0              ; жодного
    ret
all:
    mov rax, 2              ; є всі потрібні
    ret
some:
    mov rax, 1              ; є лише частина
    ret
calc ENDP

END
