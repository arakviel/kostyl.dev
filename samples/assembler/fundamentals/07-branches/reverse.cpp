#include <iostream>
#include <vector>

extern "C" void calc(long long* items, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    std::vector<long long> items(n);
    for (auto& x : items) std::cin >> x;
    calc(items.data(), n);
    for (long long x : items) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
