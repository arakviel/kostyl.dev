; адреси коду, даних і стека під час запуску
.data
marker      DWORD 1

.code

calc PROC
    lea rax, [calc]                 ; адреса першої інструкції calc
    ret
calc ENDP

data_address PROC
    lea rax, [marker]               ; адреса змінної
    ret
data_address ENDP

stack_address PROC
    mov rax, rsp                    ; адреса вершини стека
    ret
stack_address ENDP

END
