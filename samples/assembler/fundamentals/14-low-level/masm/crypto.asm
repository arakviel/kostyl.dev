; Три функції, типові для криптографії: чверть-раунд ChaCha20 і два порівняння буферів.
.code

; void quarter_round(uint32_t* s)      RCX = s; s[0..3] = a, b, c, d
quarter_round PROC
    mov eax, [rcx]                  ; a
    mov edx, [rcx + 4]              ; b
    mov r8d, [rcx + 8]              ; c
    mov r9d, [rcx + 12]             ; d
    add eax, edx                    ; a += b
    xor r9d, eax                    ; d ^= a
    rol r9d, 16                     ; d <<<= 16
    add r8d, r9d                    ; c += d
    xor edx, r8d                    ; b ^= c
    rol edx, 12                     ; b <<<= 12
    add eax, edx                    ; a += b
    xor r9d, eax                    ; d ^= a
    rol r9d, 8                      ; d <<<= 8
    add r8d, r9d                    ; c += d
    xor edx, r8d                    ; b ^= c
    rol edx, 7                      ; b <<<= 7
    mov [rcx], eax
    mov [rcx + 4], edx
    mov [rcx + 8], r8d
    mov [rcx + 12], r9d
    ret
quarter_round ENDP

; int compare_early(const uint8_t* a, const uint8_t* b, size_t n, size_t* examined)
; RCX = a, RDX = b, R8 = n, R9 = examined. Повертає 1, якщо буфери однакові.
; Виходить за першою ж різницею: час роботи залежить від того, скільки байтів збіглося.
compare_early PROC
    xor eax, eax                    ; i = 0
loop_start:
    cmp rax, r8
    je is_equal                     ; усі n байтів збіглися
    mov r10b, [rcx + rax]
    cmp r10b, [rdx + rax]
    jne mismatch                    ; перша різниця: зупинитися одразу
    inc rax
    jmp loop_start
mismatch:
    inc rax                         ; перевірено на один байт більше, ніж індекс різниці
    mov [r9], rax
    xor eax, eax
    ret
is_equal:
    mov [r9], rax
    mov eax, 1
    ret
compare_early ENDP

; int ct_equal(const uint8_t* a, const uint8_t* b, size_t n)
; RCX = a, RDX = b, R8 = n. Завжди проходить усі n байтів, гілок за даними немає.
ct_equal PROC
    xor eax, eax                    ; накопичувач різниць
    xor r9d, r9d                    ; i = 0
loop_start:
    cmp r9, r8
    je finish                       ; умова залежить лише від n
    mov r10b, [rcx + r9]
    xor r10b, [rdx + r9]            ; 0, якщо байти однакові
    or al, r10b                     ; накопичити будь-яку різницю
    inc r9
    jmp loop_start
finish:
    test al, al
    sete al                         ; 1, якщо різниць не було
    movzx eax, al
    ret
ct_equal ENDP

END
