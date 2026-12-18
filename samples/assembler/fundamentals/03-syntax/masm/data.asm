; calc() = greetingLen + SIZEOF numbers + SIZEOF table
.data
flags       BYTE  1, 0, 1, 1        ; чотири байти поспіль
numbers     DWORD 10, 20, 30, 40    ; масив із чотирьох DWORD
greeting    BYTE  "Hello", 0        ; рядок із нулем у кінці
greetingLen EQU   $ - greeting      ; довжина в байтах разом із нулем
filled      WORD  5 DUP(0FFh)       ; п'ять слів зі значенням 0FFh

.data?
table       DWORD 20 DUP(?)         ; 20 подвійних слів без значень

.code

calc PROC
    mov rax, greetingLen            ; 6
    add rax, SIZEOF numbers         ; + 16
    add rax, SIZEOF table           ; + 80
    ret
calc ENDP

END
