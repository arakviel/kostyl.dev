; pack.asm (MASM, Windows x64): стиснення й відновлення зі звітом PackInfo
;
;   int64_t rb_pack(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap, PackInfo* info)
;   int64_t rb_unpack(const uint8_t* src, uint64_t n, uint8_t* dst, uint64_t cap, const PackInfo* info)
;
; Вхід (Windows x64): rcx = src, rdx = n, r8 = dst, r9 = cap, п'ятий параметр info у стеку
; Збережувані:        rbx, r12, r13 (кожна функція повертає їх незмінними)
; Вихід:              rax = розмір результату або від'ємний код помилки
; Розкладка PackInfo (24 байти) має збігатися з rlebox.h

INFO_ORIGINAL EQU 0
INFO_PACKED   EQU 8
INFO_CHECKSUM EQU 16
INFO_PERMILLE EQU 20

RB_ERR_FORMAT EQU -2
RB_ERR_SUM    EQU -3

EXTERN rb_encode:PROC
EXTERN rb_decode:PROC
EXTERN rb_adler32:PROC

.code

rb_pack PROC
    push rbx
    push r12
    push r13                    ; три push і адреса повернення: RSP кратний 16
    sub rsp, 32                 ; тіньовий простір для викликаних функцій
    mov rbx, rcx                ; src, n та info мають пережити виклики
    mov r12, rdx
    mov r13, [rsp + 32 + 24 + 40] ; info: 5-й параметр, 32 + 3 * 8 байтів нижче за вхідну позицію
    call rb_encode              ; rcx, rdx, r8, r9 досі містять параметри
    test rax, rax
    js pack_done                ; помилка: повернути код без змін
    mov [r13 + INFO_PACKED], rax
    mov [r13 + INFO_ORIGINAL], r12
    mov rcx, rbx
    mov rdx, r12
    call rb_adler32
    mov [r13 + INFO_CHECKSUM], eax
    mov DWORD PTR [r13 + INFO_PERMILLE], 0
    test r12, r12
    jz pack_ok                  ; порожні дані: ділити на нуль не можна
    mov rax, [r13 + INFO_PACKED]
    imul rax, rax, 1000
    xor edx, edx
    div r12                     ; rax = packed * 1000 / original
    mov [r13 + INFO_PERMILLE], eax
pack_ok:
    mov rax, [r13 + INFO_PACKED]
pack_done:
    add rsp, 32
    pop r13
    pop r12
    pop rbx
    ret
rb_pack ENDP

rb_unpack PROC
    push rbx
    push r12
    push r13
    sub rsp, 32
    mov rbx, r8                 ; dst
    mov r12, [rsp + 32 + 24 + 40] ; info
    call rb_decode
    test rax, rax
    js unpack_done              ; помилка розкодування: повернути її код
    cmp rax, [r12 + INFO_ORIGINAL]
    jne unpack_format           ; розмір не збігається з тим, що записано у звіті
    mov r13, rax                ; розмір відновлених даних
    mov rcx, rbx
    mov rdx, r13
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
    add rsp, 32
    pop r13
    pop r12
    pop rbx
    ret
rb_unpack ENDP

END
