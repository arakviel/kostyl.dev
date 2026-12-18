#include <iostream>

extern "C" double calc(long long n, double x, long long k, double y);

int main() {
    long long n, k;
    double x, y;
    if (!(std::cin >> n >> x >> k >> y)) return 1;
    std::cout << calc(n, x, k, y) << '\n';
    return 0;
}
