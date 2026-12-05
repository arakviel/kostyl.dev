from _head import *

fig, axes = plt.subplots(1, 2, figsize=(11, 4))
for ax, title, counts, seconds in [(axes[0], "prefetch = 1", [16, 4], "2.0"), (axes[1], "prefetch = 100", [10, 10], "5.0")]:
    bars = ax.bar(["швидкий\n100 мс", "повільний\n500 мс"], counts, color=[GREEN, AMBER], edgecolor=INK)
    ax.bar_label(bars)
    ax.set_title(f"{title}: уся черга за {seconds} с")
    ax.set_ylim(0, 19)
    ax.spines[["top", "right"]].set_visible(False)
axes[0].set_ylabel("оброблено з 20 повідомлень")
fig.tight_layout()
save(fig, __file__)
