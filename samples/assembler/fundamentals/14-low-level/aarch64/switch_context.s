// void switch_context(Context* from, Context* to)   x0 = from, x1 = to
// Зберігає регістри, які функція зобов'язана повернути: x19-x28, x29 (FP), x30 (LR) і d8-d15.
    .text
    .global switch_context
switch_context:
    sub  sp, sp, #160
    stp  x19, x20, [sp, #0]
    stp  x21, x22, [sp, #16]
    stp  x23, x24, [sp, #32]
    stp  x25, x26, [sp, #48]
    stp  x27, x28, [sp, #64]
    stp  x29, x30, [sp, #80]        // x30 = адреса повернення в код, що викликав switch_context
    stp  d8,  d9,  [sp, #96]
    stp  d10, d11, [sp, #112]
    stp  d12, d13, [sp, #128]
    stp  d14, d15, [sp, #144]
    mov  x9, sp
    str  x9, [x0]                   // from->sp = SP: стек "заморожено"
    ldr  x9, [x1]
    mov  sp, x9                     // SP = to->sp: тепер ми на іншому стеку
    ldp  x19, x20, [sp, #0]
    ldp  x21, x22, [sp, #16]
    ldp  x23, x24, [sp, #32]
    ldp  x25, x26, [sp, #48]
    ldp  x27, x28, [sp, #64]
    ldp  x29, x30, [sp, #80]
    ldp  d8,  d9,  [sp, #96]
    ldp  d10, d11, [sp, #112]
    ldp  d12, d13, [sp, #128]
    ldp  d14, d15, [sp, #144]
    add  sp, sp, #160
    ret                             // перехід на x30 з нового стека
    .section .note.GNU-stack,"",@progbits
