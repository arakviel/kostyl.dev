; найменший елемент: RDI = адреса, RSI = кількість
section .text
global array_min

array_min:
    xor rax, rax
    test rsi, rsi
    jle done
    mov rax, [rdi]
    mov r8, 1
next:
    cmp r8, rsi
    jge done
    cmp [rdi+r8*8], rax
    jge skip                ; знакове порівняння
    mov rax, [rdi+r8*8]
skip:
    inc r8
    jmp next
done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
