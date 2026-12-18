#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>

extern "C" unsigned long long two_chains(long long n);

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
    unsigned long long result = 0;
    double ns = best_ns([&] { result = two_chains(n); });
    std::cout << std::fixed << std::setprecision(2);
    std::cout << "two chains: " << ns / (4 * n) << " ns per imul, result " << result << '\n';
    return 0;
}
