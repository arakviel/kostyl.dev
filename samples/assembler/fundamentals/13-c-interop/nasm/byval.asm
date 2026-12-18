; структури за значенням у Linux (System V)
section .text
global calc
global span_length

; long long calc(Point p): 8 байтів структури лежать прямо в RDI
calc:
    movsxd rax, edi             ; p.x: молодші 32 біти
    sar rdi, 32                 ; p.y: старші 32 біти
    add rax, rdi
    ret

; long long span_length(Span s): 16 байтів, по 8 у RDI та RSI
span_length:
    mov rax, rsi                ; s.to
    sub rax, rdi                ; s.from
    xor edi, edi                ; це копія: оригінал не зміниться
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
