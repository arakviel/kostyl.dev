from _head import *

fig, ax = canvas(11, 3.8)
box(ax, 2, 38, 18, 24, "POST\n/notifications", BLUE, size=12)
box(ax, 36, 68, 24, 22, "1. SaveChanges\nзапис у базі є", GREEN, size=12)
box(ax, 36, 10, 24, 22, "2. publish\nbroker вимкнений", RED, size=12)
box(ax, 74, 38, 24, 24, "HTTP 500\nлист не буде\nнадіслано ніколи", GREY, size=12)
arrow(ax, 21, 56, 35, 76)
arrow(ax, 21, 44, 35, 22)
arrow(ax, 61, 22, 73, 44)
arrow(ax, 61, 76, 73, 56, ls=":")
save(fig, __file__)
