; pack.asm (NASM, System V AMD64): стиснення й відновлення зі звітом PackInfo
;
;   int64_t rb_pack(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap, PackInfo* info)
;   int64_t rb_unpack(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap, const PackInfo* info)
;
; Вхід (System V):  rdi = src, rsi = n, rdx = dst, rcx = cap, r8 = info
; Збережувані:      rbx, r12, r13 (кожна функція повертає їх незмінними)
; Вихід:            rax = розмір результату або від'ємний код помилки
; Розкладка PackInfo (24 байти) має збігатися з rlebox.h

INFO_ORIGINAL equ 0
INFO_PACKED   equ 8
INFO_CHECKSUM equ 16
INFO_PERMILLE equ 20

RB_ERR_FORMAT equ -2
RB_ERR_SUM    equ -3

extern rb_encode
extern rb_decode
extern rb_adler32

section .text
global rb_pack
global rb_unpack

rb_pack:
    push rbx
    push r12
    push r13                    ; три push: RSP знову кратний 16, call можна
    mov rbx, rdi                ; src, n та info мають пережити виклики
    mov r12, rsi
    mov r10, r8                 ; info у летючому регістрі
    call rb_encode              ; rdi, rsi, rdx, rcx досі містять параметри
    test rax, rax
    js pack_done                ; помилка: повернути код без змін
    mov [r10 + INFO_PACKED], rax
    mov [r10 + INFO_ORIGINAL], r12
    mov rdi, rbx
    mov rsi, r12
    call rb_adler32
    mov [r10 + INFO_CHECKSUM], eax
    mov dword [r10 + INFO_PERMILLE], 0
    test r12, r12
    jz pack_ok                  ; порожні дані: ділити на нуль не можна
    mov rax, [r10 + INFO_PACKED]
    imul rax, rax, 1000
    xor edx, edx
    div r12                     ; rax = packed * 1000 / original
    mov [r10 + INFO_PERMILLE], eax
pack_ok:
    mov rax, [r10 + INFO_PACKED]
pack_done:
    pop r13
    pop r12
    pop rbx
    ret

rb_unpack:
    push rbx
    push r12
    push r13
    mov rbx, rdx                ; dst
    mov r12, r8                 ; info
    call rb_decode
    test rax, rax
    js unpack_done              ; помилка розкодування: повернути її код
    cmp rax, [r12 + INFO_ORIGINAL]
    jne unpack_format           ; розмір не збігається з тим, що записано у звіті
    mov r13, rax                ; розмір відновлених даних
    mov rdi, rbx
    mov rsi, r13
    call rb_adler32
    cmp eax, [r12 + INFO_CHECKSUM]
    jne unpack_sum
    mov rax, r13
    jmp unpack_done
unpack_format:
    mov rax, RB_ERR_FORMAT
    jmp unpack_done
unpack_sum:
    mov rax, RB_ERR_SUM
unpack_done:
    pop r13
    pop r12
    pop rbx
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
