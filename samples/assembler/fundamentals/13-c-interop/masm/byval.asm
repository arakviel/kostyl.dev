; структури за значенням у Windows x64
.code

; long long calc(Point p): 8 байтів структури лежать прямо в RCX
calc PROC
    movsxd rax, ecx             ; p.x: молодші 32 біти
    sar rcx, 32                 ; p.y: старші 32 біти
    add rax, rcx
    ret
calc ENDP

; long long span_length(Span s): 16 байтів, тому в RCX адреса копії
span_length PROC
    mov rax, [rcx+8]            ; s.to
    sub rax, [rcx]              ; s.from
    mov QWORD PTR [rcx], 0      ; це копія: оригінал не зміниться
    ret
span_length ENDP

END
