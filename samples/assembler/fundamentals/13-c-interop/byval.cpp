#include <iostream>

struct Point { int x; int y; };                 // 8 байтів
struct Span { long long from; long long to; };  // 16 байтів

extern "C" long long calc(Point p);
extern "C" long long span_length(Span s);

int main() {
    Point p;
    Span s;
    if (!(std::cin >> p.x >> p.y >> s.from >> s.to)) return 1;
    std::cout << "x + y = " << calc(p) << '\n';
    std::cout << "length = " << span_length(s) << '\n';
    std::cout << "from after call = " << s.from << '\n';
    return 0;
}
