; середнє значення: суму рахує функція з sum.asm
EXTERN array_sum:PROC

.code
array_mean PROC
    xor rax, rax
    test rdx, rdx
    jle done                ; ділити на нуль не можна
    push rbx
    mov rbx, rdx            ; кількість переживе виклик
    sub rsp, 32             ; тіньовий простір
    call array_sum
    add rsp, 32
    cqo                     ; RDX:RAX — сума зі знаком
    idiv rbx
    pop rbx
done:
    ret
array_mean ENDP
END
