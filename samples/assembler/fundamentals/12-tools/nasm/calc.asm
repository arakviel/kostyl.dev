; найбільший елемент масиву: RDI = адреса, RSI = кількість
section .text
global calc

calc:
    xor rax, rax            ; для порожнього масиву результат 0
    test rsi, rsi
    jle done
    mov rax, [rdi]          ; перший елемент стає максимумом
    mov r8, 1               ; індекс наступного елемента
next:
    cmp r8, rsi
    jge done
    cmp [rdi+r8*8], rax
    jle skip
    mov rax, [rdi+r8*8]     ; знайдено більший
skip:
    inc r8
    jmp next
done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
