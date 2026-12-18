#include <iostream>
#include <vector>

extern "C" void calc(long long* items, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 1) return 1;
    std::vector<long long> items(n + 1, 0);     // одне вільне місце в кінці
    for (long long i = 0; i < n; i++) std::cin >> items[i];
    calc(items.data(), n);
    for (long long x : items) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
