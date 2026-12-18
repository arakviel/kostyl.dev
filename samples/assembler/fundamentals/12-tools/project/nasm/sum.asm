; сума масиву: RDI = адреса, RSI = кількість
section .text
global array_sum

array_sum:
    xor rax, rax
    xor r8, r8
next:
    cmp r8, rsi
    jge done
    add rax, [rdi+r8*8]
    inc r8
    jmp next
done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
