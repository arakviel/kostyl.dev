; лічильник тактів TSC і порожній цикл для вимірювання
.code

ticks PROC
    lfence                          ; дочекатися попередніх інструкцій
    rdtsc                           ; EDX:EAX = лічильник
    lfence                          ; не починати наступні раніше
    shl rdx, 32
    or rax, rdx                     ; RAX = повне 64-бітне значення
    ret
ticks ENDP

spin PROC
again:
    dec rcx
    jnz again
    ret
spin ENDP

END
