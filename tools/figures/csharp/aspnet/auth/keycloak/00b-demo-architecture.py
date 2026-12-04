import sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[4]))
from _style import ACCENT, AMBER, BLUE, GREEN, GREY, INK, arrow, box, canvas, save

fig, ax = canvas(11.8, 5.4)

# Left: Browser
box(ax, 2, 54, 19, 34, "Браузер\nкористувача\n\nCookies +\nKEYCLOAK_SESSION", fc=GREY, size=10.5, weight="bold")

# Middle column: WebApp B (top), WebApp A (middle), M2mWorker (bottom)
box(ax, 30, 72, 25, 22, "WebApp B (:5002)\nOIDC Client (webapp-b)\nДемо Single Sign-On", fc=GREEN, size=10.5)
box(ax, 30, 40, 25, 22, "WebApp A (:5001)\nOIDC Client (webapp-a)\nПрофіль + виклик API", fc=BLUE, size=10.5)
box(ax, 30, 6, 25, 22, "M2mWorker (Console)\nClient Credentials\n(m2m-worker)", fc=AMBER, size=10.5)

# Right column: Keycloak (top), ProtectedApi (bottom)
box(ax, 72, 62, 26, 30, "Keycloak 26 (:8080)\nRealm: kostyl-demo\nIdentity Provider\n(OIDC + JWKS)", fc=BLUE, ec=ACCENT, lw=1.8, size=11, weight="bold")
box(ax, 72, 10, 26, 30, "ProtectedApi (:5003)\nResource Server\n(orders-api)\nJWT Bearer + ролі", fc=GREEN, size=11, weight="bold")

# Non-crossing arrows
arrow(ax, 21, 78, 30, 82)
ax.text(25.5, 84, "SSO", ha="center", va="bottom", fontsize=9.8)
arrow(ax, 21, 63, 30, 53)
ax.text(25.5, 53, "HTTP", ha="center", va="top", fontsize=9.8)

arrow(ax, 55, 83, 72, 82)
ax.text(63.5, 84, "OIDC /token", ha="center", va="bottom", fontsize=9.5)

arrow(ax, 55, 56, 72, 71)
ax.text(62.5, 66.5, "OIDC /token", ha="center", va="bottom", fontsize=9.5, bbox=dict(fc="white", ec="none", pad=1))

arrow(ax, 55, 45, 72, 31)
ax.text(62.5, 39.5, "Bearer JWT", ha="center", va="bottom", fontsize=9.5, bbox=dict(fc="white", ec="none", pad=1))

arrow(ax, 55, 17, 72, 19)
ax.text(63.5, 13.5, "Bearer JWT", ha="center", va="top", fontsize=9.5)

# M2mWorker to Keycloak curved along right-bottom? Actually straight line from top-right of M2mWorker to left-bottom of Keycloak?
# Better: curve outside right or clean dashed line
arrow(ax, 55, 23, 72, 63, rad=0.0, ls="--", color="#B45309")
ax.text(63.5, 48, "client_credentials", ha="center", va="center", fontsize=8.8, color="#B45309", bbox=dict(fc="white", ec="none", pad=1))

arrow(ax, 85, 40, 85, 62)
ax.text(86.5, 51, "JWKS", ha="left", va="center", fontsize=10, fontweight="bold", color=ACCENT)

save(fig, __file__)
