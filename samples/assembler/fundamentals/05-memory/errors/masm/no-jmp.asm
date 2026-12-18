; логічна помилка: після гілки then немає jmp
.code

calc PROC
    cmp rcx, rdx
    jg long_trip
    mov rax, rcx
    imul rax, r8            ; гілка then
long_trip:                  ; виконання «провалюється» в гілку else
    mov rax, rcx
    sub rax, rdx
    add rax, rax
    add rax, rdx
    imul rax, r8
    ret
calc ENDP

END
