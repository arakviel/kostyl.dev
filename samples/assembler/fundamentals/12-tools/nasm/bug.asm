; подвоює кожен елемент масиву: RDI = адреса, RSI = кількість
section .text
global twice

twice:
    xor r8, r8                  ; індекс
next:
    cmp r8, rsi
    jg done                     ; помилка: має бути jge
    mov rax, [rdi+r8*8]
    add rax, rax
    mov [rdi+r8*8], rax
    inc r8
    jmp next
done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
