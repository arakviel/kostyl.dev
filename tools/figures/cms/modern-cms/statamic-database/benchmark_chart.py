"""Графік реальних локальних бенчмарків Statamic 6.45: Flat-File + Stache vs Eloquent + PostgreSQL 16 (100, 1000, 5000 записів)."""
from __future__ import annotations

from pathlib import Path

import matplotlib.pyplot as plt
import numpy as np

ROOT = Path(__file__).resolve().parents[5]
OUT = ROOT / "public" / "images" / "cms" / "modern-cms" / "statamic-database" / "flat-file-vs-database-benchmarks" / "01-benchmark-flat-vs-eloquent.png"
OUT.parent.mkdir(parents=True, exist_ok=True)


def main() -> None:
    plt.rcParams["font.family"] = "DejaVu Sans"
    fig, axes = plt.subplots(1, 3, figsize=(15.5, 5.2), dpi=220)
    fig.patch.set_facecolor("#ffffff")

    counts = ["100", "1 000", "5 000"]
    x = np.arange(len(counts))
    w = 0.34

    c_flat = "#2563eb"
    c_pg = "#16a34a"
    c_warm = "#d97706"

    # Panel 1: Paginated list12 + orderBy('date', 'desc') (ms)
    ax = axes[0]
    flat_list = [0.89, 3.00, 16.22]
    pg_list = [2.59, 2.65, 2.77]
    b1 = ax.bar(x - w / 2, flat_list, width=w, label="Flat-File + Stache", color=c_flat, edgecolor="none", zorder=3)
    b2 = ax.bar(x + w / 2, pg_list, width=w, label="Eloquent + PostgreSQL 16", color=c_pg, edgecolor="none", zorder=3)
    ax.set_title("Вибірка 12 записів\norderBy(date) + limit(12)", fontsize=11.5, fontweight="bold", color="#0f172a", pad=10)
    ax.set_ylabel("Середній час, мс (менше = краще)", fontsize=10, color="#334155")
    ax.set_xlabel("Кількість записів у колекції", fontsize=10, color="#334155")
    ax.set_xticks(x)
    ax.set_xticklabels(counts, fontsize=10)
    ax.set_ylim(0, 19.5)
    ax.grid(axis="y", linestyle="--", alpha=0.45, color="#cbd5e1", zorder=0)
    ax.spines["top"].set_visible(False)
    ax.spines["right"].set_visible(False)
    for bar in b1:
        ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 0.4, f"{bar.get_height():.2f}", ha="center", va="bottom", fontsize=9, fontweight="bold", color=c_flat)
    for bar in b2:
        ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 0.4, f"{bar.get_height():.2f}", ha="center", va="bottom", fontsize=9, fontweight="bold", color=c_pg)
    ax.legend(frameon=True, facecolor="#f8fafc", edgecolor="#e2e8f0", fontsize=8.8, loc="upper left")

    # Panel 2: Peak PHP RAM usage (MB)
    ax = axes[1]
    flat_ram = [48.5, 56.5, 108.5]
    pg_ram = [42.5, 40.5, 40.5]
    b1 = ax.bar(x - w / 2, flat_ram, width=w, label="Flat-File + Stache", color=c_flat, zorder=3)
    b2 = ax.bar(x + w / 2, pg_ram, width=w, label="Eloquent + PostgreSQL 16", color=c_pg, zorder=3)
    ax.set_title("Пікова пам'ять PHP-процесу\nmemory_get_peak_usage()", fontsize=11.5, fontweight="bold", color="#0f172a", pad=10)
    ax.set_ylabel("Пам'ять, МБ (менше = краще)", fontsize=10, color="#334155")
    ax.set_xlabel("Кількість записів у колекції", fontsize=10, color="#334155")
    ax.set_xticks(x)
    ax.set_xticklabels(counts, fontsize=10)
    ax.set_ylim(0, 128)
    ax.grid(axis="y", linestyle="--", alpha=0.45, color="#cbd5e1", zorder=0)
    ax.spines["top"].set_visible(False)
    ax.spines["right"].set_visible(False)
    for bar in b1:
        ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 2.2, f"{bar.get_height():.1f}", ha="center", va="bottom", fontsize=9, fontweight="bold", color=c_flat)
    for bar in b2:
        ax.text(bar.get_x() + bar.get_width() / 2, bar.get_height() + 2.2, f"{bar.get_height():.1f}", ha="center", va="bottom", fontsize=9, fontweight="bold", color=c_pg)
    ax.legend(frameon=True, facecolor="#f8fafc", edgecolor="#e2e8f0", fontsize=8.8, loc="upper left")

    # Panel 3: Cold Stache rebuild time vs PostgreSQL (ms)
    ax = axes[2]
    warm_ms = [95.4, 505.3, 2300.7]
    ax.plot(x, warm_ms, marker="o", linewidth=2.6, markersize=8, color=c_warm, label="Flat-File: stache:warm", zorder=4)
    ax.plot(x, [0, 0, 0], marker="s", linewidth=2.2, markersize=7, linestyle="--", color=c_pg, label="Eloquent: 0 мс (без Stache)", zorder=4)
    ax.fill_between(x, warm_ms, color=c_warm, alpha=0.12, zorder=2)
    ax.set_title("Холодний прогрів індексу\nphp please stache:warm", fontsize=11.5, fontweight="bold", color="#0f172a", pad=10)
    ax.set_ylabel("Час побудови, мс", fontsize=10, color="#334155")
    ax.set_xlabel("Кількість записів у колекції", fontsize=10, color="#334155")
    ax.set_xticks(x)
    ax.set_xticklabels(counts, fontsize=10)
    ax.set_ylim(-120, 2750)
    ax.grid(axis="y", linestyle="--", alpha=0.45, color="#cbd5e1", zorder=0)
    ax.spines["top"].set_visible(False)
    ax.spines["right"].set_visible(False)
    for xi, val in zip(x, warm_ms):
        offset_x = -0.10 if xi == 1 else 0.0
        ax.text(xi + offset_x, val + 120, f"{val:.0f} мс", ha="center", va="bottom", fontsize=9.2, fontweight="bold", color="#b45309")
    ax.legend(frameon=True, facecolor="#f8fafc", edgecolor="#e2e8f0", fontsize=8.8, loc="upper left")

    fig.suptitle(
        "Реальний замір Statamic 6.45 (PHP 8.4): Flat-File + Stache проти Eloquent + PostgreSQL 16",
        fontsize=13.5,
        fontweight="bold",
        color="#0f172a",
        y=0.99,
    )
    fig.text(
        0.5,
        0.01,
        "Умови тесту: локальний стенд statamic-demo (macOS, PHP 8.4.19, PostgreSQL 16 у Docker, Blink::flush() між ітераціями, середнє по 15 прогонах)",
        ha="center",
        fontsize=8.8,
        color="#64748b",
    )
    plt.tight_layout(rect=[0, 0.04, 1, 0.93])
    plt.savefig(OUT, dpi=220, facecolor="#ffffff")
    plt.close()
    print(OUT)


if __name__ == "__main__":
    main()
