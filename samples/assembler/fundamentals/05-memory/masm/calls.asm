; calc(години, хвилини, секунди) = час у секундах
.code

calc PROC
    call to_seconds                 ; адреса наступної інструкції лягає в стек
    ret
calc ENDP

to_seconds PROC
    call to_minutes                 ; rax = години*60 + хвилини
    imul rax, rax, 60
    add rax, r8                     ; + секунди
    ret
to_seconds ENDP

to_minutes PROC
    imul rax, rcx, 60
    add rax, rdx
    ret
to_minutes ENDP

END
