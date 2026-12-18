; calc(x, n, 0): циклічний зсув 32-бітного x вліво на n бітів
section .text
global calc

calc:
    mov eax, edi                    ; x
    mov ecx, esi                    ; кількість бітів має бути в CL
    rol eax, cl
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
