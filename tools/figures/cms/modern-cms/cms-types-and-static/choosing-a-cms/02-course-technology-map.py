"""Карта технологій курсу 01.modern-cms за складністю та гнучкістю (версії грудня 2026)."""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, box, canvas, save

fig, ax = canvas(12.2, 5.4)

ax.text(50, 95, "Карта технологій курсу: від найпростішого старту до enterprise-гнучкості",
        ha="center", va="center", fontsize=13.5, fontweight="bold", color=INK)

# Осі
ax.annotate("", xy=(97, 14), xytext=(6, 14), arrowprops=dict(arrowstyle="-|>", lw=1.8, color=INK))
ax.annotate("", xy=(6, 88), xytext=(6, 14), arrowprops=dict(arrowstyle="-|>", lw=1.8, color=INK))
ax.text(52, 6, "Інженерний контроль та гнучкість кастомізації →", ha="center", va="center", fontsize=11, fontweight="bold")
ax.text(2.2, 51, "Масштабування та\nкомандна робота →", ha="center", va="center", fontsize=10.5, fontweight="bold", rotation=90)

# Точки технологій (x, y, label, color, tag)
pts = [
    (11, 20, "Publii 0.48\n(Desktop Static)", GREEN, "Основа"),
    (31, 33, "Keystatic +\nAstro 7", GREY, "Бонус"),
    (32, 53, "Ghost 6.85\n(Медіа / Headless)", BLUE, "Основа"),
    (52, 45, "Statamic 6.45\n(Flat-File / Laravel)", BLUE, "Основа"),
    (53, 68, "Strapi 5.67\n(Node Headless)", AMBER, "Бонус"),
    (73, 55, "Directus 12.7\n(SQL-first + Flows)", AMBER, "Бонус"),
    (73, 76, "Wagtail 8.1\n(Django / Python)", AMBER, "Бонус"),
    (80, 32, "Payload 3.97\n(TS + Next.js 16)", GREEN, "Бонус / F2"),
    (81, 66, "Sanity 7.1\n(Content Lake)", GREY, "Бонус"),
]

# Розставляємо без перекриттів на чіткій сітці
grid_pts = [
    (9, 19, 19, 15, "Publii 0.48\nDesktop Static\n[Тема 2–3]", GREEN),
    (9, 43, 19, 15, "Ghost 6.85\nМедіа / ActivityPub\n[Тема 5–6]", BLUE),
    (31, 27, 20, 15, "Keystatic + Astro 7\nGit-based SSG\n[Бонус 4]", GREY),
    (31, 55, 20, 16, "Statamic 6.45\nFlat-File + Eloquent\n[Тема 7–12]", BLUE),
    (54, 41, 20, 15, "Strapi 5.67\nNode.js Headless\n[Бонус 2]", AMBER),
    (54, 67, 20, 15, "Directus 12.7\nSQL-first + Flows\n[Бонус 1]", AMBER),
    (77, 23, 20, 16, "Payload 3.97\nTS + Next.js 16\n[Бонус 3 + F2]", GREEN),
    (77, 47, 20, 15, "Wagtail 8.1\nPython / Django 6.1\n[Бонус 5]", AMBER),
    (77, 71, 20, 15, "Sanity 7.1\nContent Lake + GROQ\n[Бонус 6]", GREY),
]

for x, y, w, h, label, fc in grid_pts:
    box(ax, x, y, w, h, label, fc=fc, size=9.2, weight="bold")

save(fig, __file__)
