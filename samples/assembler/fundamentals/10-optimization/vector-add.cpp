#include <iostream>
#include <vector>

extern "C" void calc(const int* a, const int* b, int* c, long long count);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 0) return 1;
    std::vector<int> a(n), b(n), c(n);
    for (int& x : a) std::cin >> x;
    for (int& x : b) std::cin >> x;
    calc(a.data(), b.data(), c.data(), n);
    for (int x : c) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
