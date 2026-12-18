; calc(x, n, 0): циклічний зсув 32-бітного x вліво на n бітів
.code

calc PROC
    mov eax, ecx                    ; x
    mov ecx, edx                    ; кількість бітів має бути в CL
    rol eax, cl
    ret
calc ENDP

END
