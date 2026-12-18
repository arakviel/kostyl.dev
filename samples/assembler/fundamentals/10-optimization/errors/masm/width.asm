; регістри різної ширини в одній інструкції
.code

calc PROC
    vpaddd ymm0, xmm1, ymm2
    ret
calc ENDP

END
