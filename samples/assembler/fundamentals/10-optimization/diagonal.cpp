#include <iostream>
#include <vector>

extern "C" long long calc(const long long* matrix, long long n);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 1) return 1;
    std::vector<long long> matrix(n * n);
    for (long long i = 0; i < n * n; ++i) matrix[i] = i + 1;
    std::cout << calc(matrix.data(), n) << '\n';
    return 0;
}
