"""Як поштовий провайдер перевіряє лист: SPF, DKIM, DMARC та One-Click Unsubscribe."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import AMBER, BLUE, GREEN, GREY, arrow, box, canvas, save

fig, ax = canvas(12.5, 4.4)

# Верхній ряд: Сервер -> Провайдер <-> DNS
box(ax, 1, 58, 24, 28, "Ваш сервер\nFrom: noreply@site.ua\n+ DKIM-Signature\n+ List-Unsubscribe-Post", fc=BLUE, size=10.5)
box(ax, 37, 58, 27, 28, "Поштовий провайдер\n(Gmail / Outlook)\nперевіряє збіг домену", fc=GREEN, size=10.5)
box(ax, 74, 58, 25, 28, "DNS домену site.ua\n1. SPF: дозволені IP\n2. DKIM: публічний ключ\n3. DMARC: політика (reject)", fc=AMBER, size=10.5)

arrow(ax, 25.5, 72, 36.5, 72, "SMTP-лист", size=10)
arrow(ax, 64.5, 77, 73.5, 77, "DNS-запит", size=9.5)
arrow(ax, 73.5, 65, 64.5, 65)
ax.text(69, 60.5, "TXT-записи", ha="center", va="top", fontsize=9.5)

# Нижній ряд: результати перевірки
box(ax, 4, 8, 28, 24, "SPF + DKIM збіглись\nDMARC = pass\nЛист іде у Вхідні", fc=GREEN, size=10.5)
box(ax, 36, 8, 29, 24, "Ключ або IP не збіглись\nDMARC = quarantine / reject\nСпам або відмова 5xx", fc=GREY, size=10.5)
box(ax, 69, 8, 29, 24, "RFC 8058 (розсилки)\nКнопка «Відписатися»\nPOST без входу на сайт", fc=BLUE, size=10.5)

arrow(ax, 43, 57.5, 19, 32.5)
arrow(ax, 50.5, 57.5, 50.5, 32.5)
arrow(ax, 58, 57.5, 82, 32.5)

save(fig, __file__)
