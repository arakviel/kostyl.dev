; calc(a, b, r, n): r = a + b для чисел із n слів по 64 біти
section .text
global calc

calc:
    mov r10, 0              ; номер слова
    clc                     ; CF = 0 для наймолодшого слова
.next:
    mov rax, [rdi+r10*8]
    adc rax, [rsi+r10*8]    ; слово a + слово b + CF
    mov [rdx+r10*8], rax    ; результат; CF не змінився
    inc r10                 ; inc не чіпає CF
    dec rcx                 ; dec теж; ZF = 1 після останнього слова
    jnz .next
    mov rax, 0
    adc rax, 0              ; повернути останнє перенесення
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
