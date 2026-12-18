#include <iostream>

struct Point { int x; int y; };

extern "C" Point calc(Point p);

int main() {
    Point p;
    if (!(std::cin >> p.x >> p.y)) return 1;
    Point q = calc(p);
    std::cout << q.x << ' ' << q.y << '\n';
    return 0;
}
