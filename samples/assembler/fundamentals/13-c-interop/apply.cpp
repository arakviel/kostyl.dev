#include <iostream>

extern "C" long long calc(long long (*f)(long long), long long x);

static long long triple(long long v) { return v * 3; }
static long long square(long long v) { return v * v; }

int main() {
    long long x;
    if (!(std::cin >> x)) return 1;
    std::cout << calc(triple, x) << ' ' << calc(square, x) << '\n';
    return 0;
}
