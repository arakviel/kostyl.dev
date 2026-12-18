; calc(data, n): сортує масив функцією qsort із власним порівнянням
EXTERN qsort:PROC

.code

calc PROC
    sub rsp, 40
    mov r8d, 8                  ; 3-й: розмір елемента (data в RCX, n в RDX уже є)
    lea r9, compare             ; 4-й: адреса функції порівняння
    call qsort
    add rsp, 40
    ret
calc ENDP

; int compare(const void* a, const void* b): -1, 0 або 1
compare PROC
    mov rax, [rcx]              ; *a
    cmp rax, [rdx]              ; порівняти з *b
    setg al                     ; 1, якщо *a > *b
    setl cl                     ; 1, якщо *a < *b
    movzx eax, al
    movzx ecx, cl
    sub eax, ecx
    ret
compare ENDP

END
