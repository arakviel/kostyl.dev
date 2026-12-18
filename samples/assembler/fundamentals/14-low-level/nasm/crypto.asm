; Три функції, типові для криптографії: чверть-раунд ChaCha20 і два порівняння буферів.
section .text
global quarter_round
global compare_early
global ct_equal

; void quarter_round(uint32_t* s)      RDI = s; s[0..3] = a, b, c, d
quarter_round:
    mov eax, [rdi]                  ; a
    mov edx, [rdi + 4]              ; b
    mov r8d, [rdi + 8]              ; c
    mov r9d, [rdi + 12]             ; d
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
    mov [rdi], eax
    mov [rdi + 4], edx
    mov [rdi + 8], r8d
    mov [rdi + 12], r9d
    ret

; int compare_early(const uint8_t* a, const uint8_t* b, size_t n, size_t* examined)
; RDI = a, RSI = b, RDX = n, RCX = examined. Повертає 1, якщо буфери однакові.
; Виходить за першою ж різницею: час роботи залежить від того, скільки байтів збіглося.
compare_early:
    xor eax, eax                    ; i = 0
.loop:
    cmp rax, rdx
    je .equal                       ; усі n байтів збіглися
    mov r8b, [rdi + rax]
    cmp r8b, [rsi + rax]
    jne .different                  ; перша різниця: зупинитися одразу
    inc rax
    jmp .loop
.different:
    inc rax                         ; перевірено на один байт більше, ніж індекс різниці
    mov [rcx], rax
    xor eax, eax
    ret
.equal:
    mov [rcx], rax
    mov eax, 1
    ret

; int ct_equal(const uint8_t* a, const uint8_t* b, size_t n)
; RDI = a, RSI = b, RDX = n. Завжди проходить усі n байтів, гілок за даними немає.
ct_equal:
    xor eax, eax                    ; накопичувач різниць
    xor ecx, ecx                    ; i = 0
.loop:
    cmp rcx, rdx
    je .done                        ; умова залежить лише від n
    mov r8b, [rdi + rcx]
    xor r8b, [rsi + rcx]            ; 0, якщо байти однакові
    or al, r8b                      ; накопичити будь-яку різницю
    inc rcx
    jmp .loop
.done:
    test al, al
    sete al                         ; 1, якщо різниць не було
    movzx eax, al
    ret

section .note.GNU-stack noalloc noexec nowrite progbits
