#include <iostream>
#include <vector>

extern "C" long long calc(const int* items, long long count, int limit);

int main() {
    long long n;
    int limit;
    if (!(std::cin >> limit >> n) || n < 1) return 1;
    std::vector<int> items(n);
    for (int& x : items) std::cin >> x;
    std::cout << calc(items.data(), n, limit) << '\n';
    return 0;
}
