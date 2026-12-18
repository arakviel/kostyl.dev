#include <iostream>
#include <vector>

extern "C" long long calc(const long long* items, long long count, long long key);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    long long key;
    std::cin >> key;
    std::vector<long long> items(n);
    for (auto& x : items) std::cin >> x;
    std::cout << calc(items.data(), n, key) << '\n';
    return 0;
}
