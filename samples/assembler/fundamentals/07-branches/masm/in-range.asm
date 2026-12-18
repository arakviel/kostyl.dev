; calc(items, count, lo, hi) = скільки елементів масиву int лежить у [lo; hi]
.code

calc PROC
    mov rax, 0                      ; кількість
    mov r10, 0                      ; i = 0
check:
    cmp r10, rdx
    jge finish
    mov r11d, [rcx + r10*4]         ; int займає 4 байти
    cmp r11d, r8d
    jl next_item                    ; continue
    cmp r11d, r9d
    jg next_item                    ; continue
    inc rax
next_item:
    inc r10
    jmp check
finish:
    ret
calc ENDP

END
