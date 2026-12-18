; calc(години, хвилини, секунди) = час у мілісекундах
.code

calc PROC
    call to_milliseconds
    ret
calc ENDP

to_milliseconds PROC
    call to_seconds
    imul rax, rax, 1000
    ret
to_milliseconds ENDP

to_seconds PROC
    call to_minutes
    imul rax, rax, 60
    add rax, r8
    ret
to_seconds ENDP

to_minutes PROC
    imul rax, rcx, 60
    add rax, rdx
    ret
to_minutes ENDP

END
