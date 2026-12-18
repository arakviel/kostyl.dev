; calc(items, count, lo, hi) = скільки елементів масиву int лежить у [lo; hi]
section .text
global calc

calc:
    mov rax, 0                      ; кількість
    mov r10, 0                      ; i = 0
.check:
    cmp r10, rsi
    jge .finish
    mov r11d, [rdi + r10*4]         ; int займає 4 байти
    cmp r11d, edx
    jl .next_item                   ; continue
    cmp r11d, ecx
    jg .next_item                   ; continue
    inc rax
.next_item:
    inc r10
    jmp .check
.finish:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
