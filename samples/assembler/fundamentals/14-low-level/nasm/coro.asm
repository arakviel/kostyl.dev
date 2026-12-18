; void switch_context(Context* from, Context* to)   RDI = from, RSI = to
; Зберігає регістри, які функція зобов'язана повернути, в стек поточної співпрограми,
; запам'ятовує RSP у from, бере RSP з to й відновлює регістри з іншого стека.
section .text
global switch_context

switch_context:
    push rbp
    push rbx
    push r12
    push r13
    push r14
    push r15
    mov [rdi], rsp                  ; from->sp = RSP: стек "заморожено"
    mov rsp, [rsi]                  ; RSP = to->sp: тепер ми на іншому стеку
    pop r15
    pop r14
    pop r13
    pop r12
    pop rbx
    pop rbp
    ret                             ; адреса повернення береться з нового стека

section .note.GNU-stack noalloc noexec nowrite progbits
