; rle.asm (NASM, System V AMD64): стиснення серій і відновлення
;
;   int64_t rb_encode(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap)
;   int64_t rb_decode(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap)
;
; Вхід (угода System V):  rdi = src, rsi = n, rdx = dst, rcx = cap
; Усередині обох функцій: rcx = src, rdx = n, r8 = dst, r9 = cap
;                         rax = записано, r10 = лічильник, r11 = байт
; Вихід:  rax = кількість записаних байтів або від'ємний код помилки
; Змінюються лише летючі регістри; стек не використовується

RB_ERR_SMALL  equ -1
RB_ERR_FORMAT equ -2

section .text
global rb_encode
global rb_decode

rb_encode:
    mov r8, rdx                 ; перенести параметри на місця, спільні для обох угод
    mov r9, rcx
    mov rcx, rdi
    mov rdx, rsi
    xor eax, eax                ; записано 0 байтів
enc_next:
    test rdx, rdx
    jz enc_done                 ; вхід вичерпано
    movzx r11d, byte [rcx]      ; байт нової серії
    mov r10d, 1                 ; довжина серії
enc_scan:
    cmp r10, rdx
    jae enc_emit                ; далі вхід закінчився
    cmp r10, 255
    jae enc_emit                ; лічильник серії вміщує лише 255
    cmp [rcx + r10], r11b
    jne enc_emit                ; серія обірвалася
    inc r10
    jmp enc_scan
enc_emit:
    cmp r9, 2
    jb enc_small                ; для пари (кількість, байт) немає місця
    mov [r8 + rax], r10b
    mov [r8 + rax + 1], r11b
    add rax, 2
    sub r9, 2
    add rcx, r10                ; пропустити серію у вході
    sub rdx, r10
    jmp enc_next
enc_small:
    mov rax, RB_ERR_SMALL
enc_done:
    ret

rb_decode:
    mov r8, rdx
    mov r9, rcx
    mov rcx, rdi
    mov rdx, rsi
    xor eax, eax
    test dl, 1
    jnz dec_bad                 ; довжина потоку має бути парною
dec_next:
    test rdx, rdx
    jz dec_done
    movzx r10d, byte [rcx]      ; кількість повторів
    test r10d, r10d
    jz dec_bad                  ; нуль повторів у коректному потоці не трапляється
    cmp r10, r9
    ja dec_small                ; серія не поміститься у вихідний буфер
    movzx r11d, byte [rcx + 1]  ; байт серії
    add rcx, 2
    sub rdx, 2
    sub r9, r10
    add rax, r10
dec_fill:
    mov [r8], r11b
    inc r8
    dec r10
    jnz dec_fill
    jmp dec_next
dec_small:
    mov rax, RB_ERR_SMALL
    ret
dec_bad:
    mov rax, RB_ERR_FORMAT
dec_done:
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
