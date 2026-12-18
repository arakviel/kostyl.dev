#include <iostream>
#include <vector>

extern "C" long long calc(long long* items, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    std::vector<long long> items(n);
    for (auto& x : items) std::cin >> x;
    long long swaps = calc(items.data(), n);
    for (long long x : items) std::cout << x << ' ';
    std::cout << "| swaps: " << swaps << '\n';
    return 0;
}
