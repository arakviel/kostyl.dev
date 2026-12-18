#include <iostream>
#include <vector>

extern "C" void calc(int* items, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    std::vector<int> items(n);
    for (auto& x : items) std::cin >> x;
    calc(items.data(), n);
    for (int x : items) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
