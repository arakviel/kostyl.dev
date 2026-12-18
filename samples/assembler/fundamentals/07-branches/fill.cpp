#include <iostream>
#include <vector>

extern "C" void calc(long long* items, long long count, long long value);

int main() {
    long long n, value;
    if (!(std::cin >> n >> value) || n < 0) return 1;
    std::vector<long long> items(n + 1, -1);    // останній елемент функція не чіпає
    calc(items.data(), n, value);
    for (long long x : items) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
