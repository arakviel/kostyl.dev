; calc(page_size, processors): розмір сторінки та кількість процесорів через Windows API
EXTERN GetSystemInfo:PROC

.code

calc PROC
    push rbx
    push rsi
    sub rsp, 88                     ; 32 тіньовий, 48 SYSTEM_INFO, 8 вирівнювання
    mov rbx, rcx                    ; куди записати розмір сторінки
    mov rsi, rdx                    ; куди записати кількість процесорів
    lea rcx, [rsp+32]               ; адреса структури SYSTEM_INFO
    call GetSystemInfo
    mov eax, DWORD PTR [rsp+32+4]   ; dwPageSize: зміщення 4
    mov [rbx], rax
    mov eax, DWORD PTR [rsp+32+32]  ; dwNumberOfProcessors: зміщення 32
    mov [rsi], rax
    add rsp, 88
    pop rsi
    pop rbx
    ret
calc ENDP

END
