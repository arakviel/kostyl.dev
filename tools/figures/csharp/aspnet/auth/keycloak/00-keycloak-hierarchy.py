import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.5, 5.2)

# Top: Keycloak Server
box(ax, 27, 82, 46, 13, "Keycloak Server (localhost:8080)", fc=BLUE, ec=ACCENT, lw=1.8, size=12.5, weight="bold")

# Left: master realm
box(ax, 3, 52, 26, 20, "Realm: master\nЛише для адміністрування\nсамого Keycloak", fc=GREY, size=11)

# Right: kostyl-demo realm container
box(ax, 33, 6, 65, 66, "", fc="#F8FAFC", ec=ACCENT, lw=1.6)
ax.text(65.5, 67, "Realm: kostyl-demo (ізольований простір застосунків)", ha="center", va="center",
        fontsize=12.5, fontweight="bold", color=ACCENT)

arrow(ax, 42, 82, 16, 72)
arrow(ax, 58, 82, 65.5, 72)

# Inside kostyl-demo
box(ax, 36, 42, 28, 19, "Clients\nwebapp-a, webapp-b\norders-api, m2m-worker", fc=BLUE, size=11)
box(ax, 67, 42, 28, 19, "Client Scopes & Mappers\norders-api-audience\n(додає aud у JWT)", fc=AMBER, size=11)

box(ax, 36, 12, 18, 20, "Roles\nRealm: admin,\nstudent\nClient: orders.*", fc=GREEN, size=10.5)
box(ax, 56.5, 12, 18, 20, "Groups\nengineering\nadministrators", fc=GREY, size=10.5)
box(ax, 77, 12, 18, 20, "Users\nolena\ntaras", fc=GREEN, size=10.5)

arrow(ax, 67, 51.5, 64, 51.5)
arrow(ax, 54, 22, 56.5, 22)
arrow(ax, 74.5, 22, 77, 22)

save(fig, __file__)
