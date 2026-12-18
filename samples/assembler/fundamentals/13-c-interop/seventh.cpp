#include <iostream>

extern "C" long long calc(long long a, long long b, long long c,
                          long long d, long long e, long long f);

int main() {
    long long a, b, c, d, e, f;
    if (!(std::cin >> a >> b >> c >> d >> e >> f)) return 1;
    std::cout << calc(a, b, c, d, e, f) << '\n';
    return 0;
}
