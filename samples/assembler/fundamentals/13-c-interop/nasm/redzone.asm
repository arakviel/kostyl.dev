; локальна змінна зі значенням 7777 і виклик sum4(1, 2, 3, 4)
section .text
global calc
global broken
extern sum4

calc:
    sub rsp, 8                  ; місце для локальної; заодно вирівнювання
    mov qword [rsp], 7777       ; вище RSP: це наша пам'ять
    mov edi, 1
    mov esi, 2
    mov edx, 3
    mov ecx, 4
    call sum4
    mov rax, [rsp]
    add rsp, 8
    ret

broken:
    sub rsp, 8                  ; лише вирівнювання
    mov qword [rsp-8], 7777     ; нижче RSP: червона зона
    mov edi, 1
    mov esi, 2
    mov edx, 3
    mov ecx, 4
    call sum4                   ; call записує адресу повернення саме в [rsp-8]
    mov rax, [rsp-8]
    add rsp, 8
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
