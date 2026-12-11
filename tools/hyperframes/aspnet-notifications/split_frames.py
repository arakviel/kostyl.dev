"""Split a storyboard frame into its top-level elements."""
from html.parser import HTMLParser
VOID = {"img", "br", "rect", "path", "circle", "ellipse"}

class _S(HTMLParser):
    def __init__(self, src):
        super().__init__(convert_charrefs=False)
        self.src, self.depth, self.start, self.out = src, 0, 0, []
        self.lines = [0]
        for ln in src.split("\n"):
            self.lines.append(self.lines[-1] + len(ln) + 1)
        self.feed(src)
    def _pos(self):
        l, c = self.getpos()
        return self.lines[l - 1] + c
    def handle_starttag(self, tag, attrs):
        if self.depth == 0:
            self.start = self._pos()
        if tag == "img":
            if self.depth == 0:
                self.out.append(self.src[self.start:self.start + len(self.get_starttag_text())])
            return
        self.depth += 1
    def handle_startendtag(self, tag, attrs):
        if self.depth == 0:
            p = self._pos(); self.out.append(self.src[p:p + len(self.get_starttag_text())])
    def handle_endtag(self, tag):
        self.depth -= 1
        if self.depth == 0:
            end = self.src.index(">", self._pos()) + 1
            self.out.append(self.src[self.start:end])

def split(html):
    return _S(html).out
