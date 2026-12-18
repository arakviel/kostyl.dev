; calc(data, i, value): замінити data[i] на value, повернути старе значення + data[0]
.code

calc PROC
    movsxd rax, DWORD PTR [rcx + rdx*4]     ; rax = старе data[i]
    mov [rcx + rdx*4], r8d                  ; data[i] = value
    movsxd r9, DWORD PTR [rcx]              ; r9 = data[0] уже після запису
    add rax, r9
    ret
calc ENDP

END
