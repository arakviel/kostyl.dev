; calc(unit, n) = секунди: unit 0 - n, 1 - n*60, 2 - n*3600, інше - -1
default rel

section .text
global calc

calc:
    cmp rdi, 2
    ja .other
    lea rax, [table]
    jmp [rax + rdi*8]
.from_seconds:
    mov rax, rsi
    ret
.from_minutes:
    imul rax, rsi, 60
    ret
.from_hours:
    imul rax, rsi, 3600
    ret
.other:
    mov rax, -1
    ret

section .data
table: dq calc.from_seconds, calc.from_minutes, calc.from_hours

section .note.GNU-stack noalloc noexec nowrite progbits
