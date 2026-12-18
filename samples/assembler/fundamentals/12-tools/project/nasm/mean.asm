; середнє значення: суму рахує функція з sum.asm
extern array_sum

section .text
global array_mean

array_mean:
    xor rax, rax
    test rsi, rsi
    jle done                ; ділити на нуль не можна
    push rbx
    mov rbx, rsi            ; кількість переживе виклик
    call array_sum
    cqo                     ; RDX:RAX — сума зі знаком
    idiv rbx
    pop rbx
done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
