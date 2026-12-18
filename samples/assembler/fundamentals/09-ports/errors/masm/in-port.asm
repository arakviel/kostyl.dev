; читання порту 60h (клавіатура) прямо з програми користувача
.code

calc PROC
    in al, 60h              ; у кільці 3 ця інструкція заборонена
    movzx eax, al
    ret
calc ENDP

END
