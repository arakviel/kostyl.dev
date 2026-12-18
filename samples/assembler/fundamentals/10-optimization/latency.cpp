#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>

extern "C" unsigned long long chained(long long n);
extern "C" unsigned long long independent(long long n);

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
    if (!(std::cin >> n) || n < 1) return 1;
    unsigned long long a = 0, b = 0;
    double chained_ns = best_ns([&] { a = chained(n); });
    double independent_ns = best_ns([&] { b = independent(n); });

    std::cout << std::fixed << std::setprecision(2);
    std::cout << "chained:     " << chained_ns / (4 * n) << " ns per imul, result " << a << '\n';
    std::cout << "independent: " << independent_ns / (4 * n) << " ns per imul, result " << b << '\n';
    std::cout << "ratio: " << chained_ns / independent_ns << '\n';
    return 0;
}
