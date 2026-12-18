; лічильник тактів TSC і порожній цикл для вимірювання
default rel
section .text
global ticks, spin

ticks:
    lfence                          ; дочекатися попередніх інструкцій
    rdtsc                           ; EDX:EAX = лічильник
    lfence                          ; не починати наступні раніше
    shl rdx, 32
    or rax, rdx                     ; RAX = повне 64-бітне значення
    ret

spin:
.again:
    dec rdi
    jnz .again
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
