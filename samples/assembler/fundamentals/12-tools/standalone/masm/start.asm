; програма без C++: лише асемблер і одна функція Windows
EXTERN ExitProcess:PROC

.code
main PROC
    sub rsp, 40             ; тіньовий простір і вирівнювання
    mov ecx, 7              ; код завершення програми
    call ExitProcess        ; назад керування не повертається
main ENDP
END
