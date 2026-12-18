#include <iostream>
#include <vector>

extern "C" long long calc(const int* items, long long count, int lo, int hi);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    int lo, hi;
    std::cin >> lo >> hi;
    std::vector<int> items(n);
    for (auto& x : items) std::cin >> x;
    std::cout << calc(items.data(), n, lo, hi) << '\n';
    return 0;
}
