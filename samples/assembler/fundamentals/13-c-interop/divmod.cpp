#include <iostream>

struct DivResult { long long quot; long long rem; };

extern "C" DivResult calc(long long a, long long b);

int main() {
    long long a, b;
    if (!(std::cin >> a >> b) || b == 0) return 1;
    DivResult r = calc(a, b);
    std::cout << r.quot << ' ' << r.rem << '\n';
    return 0;
}
