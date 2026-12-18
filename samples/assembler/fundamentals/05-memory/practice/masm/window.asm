; calc(i) = 4 байти з позиції i як число без знака, або -1
.data
octets      BYTE 1, 2, 3, 4, 5, 6, 7, 8

.code

calc PROC
    cmp rcx, 4
    ja outside              ; дозволені позиції 0..4
    lea r8, [octets]
    mov eax, [r8 + rcx]     ; little-endian: перший байт молодший
    ret
outside:
    mov rax, -1
    ret
calc ENDP

END
