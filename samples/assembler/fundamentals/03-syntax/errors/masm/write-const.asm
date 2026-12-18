; calc(a, b, c) = a + b - c + FEE - discount + base
FEE         EQU 50                  ; символьна константа

.const
discount    QWORD 5                 ; дані лише для читання

.data
base        QWORD 100               ; дані з початковим значенням

.data?
last        QWORD ?                 ; місце без початкового значення

.code

calc PROC
    mov rax, rcx                    ; rax = a
    add rax, rdx                    ; rax = a + b
    sub rax, r8                     ; rax = a + b - c
    add rax, FEE                    ; + 50
    sub rax, discount               ; - 5
    mov discount, rax               ; помилка: .const лише для читання
    add rax, base                   ; + 100
    ret
calc ENDP

END
