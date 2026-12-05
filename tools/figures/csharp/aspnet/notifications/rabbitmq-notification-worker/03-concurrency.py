from _head import *

fig, ax = plt.subplots(figsize=(9, 3))
bars = ax.barh(["concurrency = 5", "concurrency = 1"], [1.0, 5.1], color=[GREEN, AMBER], edgecolor=INK)
ax.bar_label(bars, labels=["1.0 с", "5.1 с"], padding=4)
ax.set_xlim(0, 6)
ax.set_title("Один worker, 10 листів по 500 мс, prefetch = 10")
ax.spines[["top", "right"]].set_visible(False)
fig.tight_layout()
save(fig, __file__)
