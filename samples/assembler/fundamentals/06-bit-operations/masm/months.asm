; calc(a, b) = за скільки місяців по a гривень накопичиться не менше b, a > 0
.code

calc PROC
    mov rax, 0              ; місяців
    mov r9, 0               ; накопичено
next:
    cmp r9, rdx             ; накопичено >= b?
    jge done                ; так: вийти (числа зі знаком)
    add r9, rcx             ; ще один внесок
    inc rax
    jmp next                ; назад до перевірки
done:
    ret
calc ENDP

END
