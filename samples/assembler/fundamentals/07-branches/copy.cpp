#include <iostream>
#include <vector>

extern "C" void calc(long long* target, const long long* source, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    std::vector<long long> source(n);
    for (auto& x : source) std::cin >> x;
    std::vector<long long> target(n + 1, -1);   // останній елемент функція не чіпає
    calc(target.data(), source.data(), n);
    for (long long x : target) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
