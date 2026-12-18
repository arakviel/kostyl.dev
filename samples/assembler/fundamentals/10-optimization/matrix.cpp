#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" long long sum_rows(const int* matrix, long long n);
extern "C" long long sum_columns(const int* matrix, long long n);

// найкращий із 7 запусків, у наносекундах
template <class F>
double best_ns(F action) {
    double best = 1e300;
    for (int run = 0; run < 7; ++run) {
        auto start = std::chrono::steady_clock::now();
        action();
        std::chrono::duration<double, std::nano> time = std::chrono::steady_clock::now() - start;
        best = std::min(best, time.count());
    }
    return best;
}

int main() {
    long long n;
    std::cout << std::fixed << std::setprecision(2);
    while (std::cin >> n) {
        std::vector<int> matrix(n * n, 1);
        long long repeat = std::max(1LL, 4096LL * 4096 / (n * n));   // щоразу 16 М звернень
        long long a = 0, b = 0;
        double rows = best_ns([&] { for (long long r = 0; r < repeat; ++r) a = sum_rows(matrix.data(), n); });
        double columns = best_ns([&] { for (long long r = 0; r < repeat; ++r) b = sum_columns(matrix.data(), n); });
        double elements = static_cast<double>(n * n * repeat);
        std::cout << "n = " << n << " (" << n * n * 4 / 1024 << " KB): rows " << rows / elements
                  << " ns, columns " << columns / elements << " ns, sums " << a << ' ' << b << '\n';
    }
    return 0;
}
