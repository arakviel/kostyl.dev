; calc(x) = probe(x): виклик функції C++ із вирівняним стеком
EXTERN probe:PROC

.code

calc PROC
    sub rsp, 40             ; 32 байти тіньового простору + 8 для вирівнювання
    call probe              ; x уже в RCX
    add rsp, 40
    ret
calc ENDP

END
