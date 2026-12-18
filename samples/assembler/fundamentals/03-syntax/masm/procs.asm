; calc(a, b, c) = a + b + bonus
EXTERN bonus:QWORD                  ; змінна визначена в main.cpp

.code

calc PROC
    mov rax, rcx                    ; rax = a
    add rax, rdx                    ; rax = a + b
    jmp done                        ; перейти до мітки done
    add rax, rax                    ; ця інструкція не виконується
done:
    add rax, bonus                  ; + 1000
    ret
calc ENDP

twice PROC                          ; друга функція в тому самому файлі
    mov rax, rcx
    add rax, rax
    jmp done                        ; своя мітка done, локальна для twice
done:
    ret
twice ENDP

END
