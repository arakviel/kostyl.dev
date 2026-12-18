#include <iostream>

struct MinMax { long long min; long long max; };

extern "C" MinMax calc(long long a, long long b, long long c);

int main() {
    long long a, b, c;
    if (!(std::cin >> a >> b >> c)) return 1;
    MinMax r = calc(a, b, c);
    std::cout << "min " << r.min << ", max " << r.max << '\n';
    return 0;
}
