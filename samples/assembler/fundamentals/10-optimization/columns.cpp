#include <iostream>
#include <vector>

extern "C" void calc(const long long* matrix, long long n, long long* out);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 1) return 1;
    std::vector<long long> matrix(n * n), out(n);
    for (auto& x : matrix) std::cin >> x;
    calc(matrix.data(), n, out.data());
    for (long long x : out) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
