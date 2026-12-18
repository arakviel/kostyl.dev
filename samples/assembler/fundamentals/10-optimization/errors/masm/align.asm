; movdqa вимагає адресу, кратну 16
.code

calc PROC
    sub rsp, 40
    movdqa xmm0, xmmword ptr [rsp+4]    ; адреса не кратна 16
    movd eax, xmm0
    add rsp, 40
    ret
calc ENDP

END
