; calc(data, n): сортує масив функцією qsort із власним порівнянням
default rel
extern qsort

section .text
global calc

calc:
    sub rsp, 8
    mov edx, 8                  ; 3-й: розмір елемента (data в RDI, n в RSI уже є)
    lea rcx, [compare]          ; 4-й: адреса функції порівняння
    call qsort wrt ..plt
    add rsp, 8
    ret

; int compare(const void* a, const void* b): -1, 0 або 1
compare:
    mov rax, [rdi]              ; *a
    cmp rax, [rsi]              ; порівняти з *b
    setg al                     ; 1, якщо *a > *b
    setl cl                     ; 1, якщо *a < *b
    movzx eax, al
    movzx ecx, cl
    sub eax, ecx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
