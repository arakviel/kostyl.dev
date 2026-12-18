; adler.asm (NASM, System V AMD64): контрольна сума Adler-32
;
;   uint32_t rb_adler32(const uint8_t* data, uint64_t n)
;
; Вхід (System V):  rdi = data, rsi = n
; Усередині:        rcx = data, rdx = n, r8d = A, r9d = B, r10d = тимчасове, r11d = 65521
; Вихід:            eax = (B << 16) | A
; Змінюються лише летючі регістри; стек не використовується

MOD_ADLER equ 65521

section .text
global rb_adler32

rb_adler32:
    mov rcx, rdi
    mov rdx, rsi
    mov r8d, 1                  ; A = 1
    xor r9d, r9d                ; B = 0
    mov r11d, MOD_ADLER
adl_next:
    test rdx, rdx
    jz adl_done
    movzx eax, byte [rcx]
    add r8d, eax                ; A += байт
    mov r10d, r8d
    sub r10d, r11d              ; A - 65521
    cmovae r8d, r10d            ; якщо A >= 65521, A -= 65521
    add r9d, r8d                ; B += A
    mov r10d, r9d
    sub r10d, r11d
    cmovae r9d, r10d            ; якщо B >= 65521, B -= 65521
    inc rcx
    dec rdx
    jmp adl_next
adl_done:
    shl r9d, 16
    or r9d, r8d
    mov eax, r9d
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
