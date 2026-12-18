; calc(права): дозволити запис, заборонити запуск, перемкнути «прихований»
FLAG_READ   EQU 1           ; біт 0
FLAG_WRITE  EQU 2           ; біт 1
FLAG_EXEC   EQU 4           ; біт 2
FLAG_HIDDEN EQU 8           ; біт 3

.code

calc PROC
    mov rax, rcx            ; rax = поточні права
    or rax, FLAG_WRITE      ; дозволити запис
    and rax, NOT FLAG_EXEC  ; заборонити запуск
    xor rax, FLAG_HIDDEN    ; перемкнути «прихований»
    ret
calc ENDP

END
