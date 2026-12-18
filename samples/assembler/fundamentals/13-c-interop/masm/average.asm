; calc(a, b, c): друкує середнє значення, повертає суму
includelib legacy_stdio_definitions.lib
EXTERN printf:PROC

.data
fmt   BYTE "average = %.3f", 10, 0
three REAL8 3.0

.code

calc PROC
    sub rsp, 40
    add rcx, rdx
    add rcx, r8
    mov [rsp+32], rcx           ; сума
    cvtsi2sd xmm1, rcx
    divsd xmm1, [three]         ; 2-й аргумент: XMM1
    movq rdx, xmm1              ; і та сама копія в RDX: так вимагає printf
    lea rcx, [fmt]
    call printf
    mov rax, [rsp+32]
    add rsp, 40
    ret
calc ENDP

END
