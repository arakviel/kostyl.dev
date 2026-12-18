#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" long long slow(const long long* items, long long count, long long total, long long parts);
extern "C" long long fast(const long long* items, long long count, long long total, long long parts);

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
    long long count, total, parts;
    if (!(std::cin >> count >> total >> parts) || count < 1 || parts == 0) return 1;
    std::vector<long long> items(count, 3);
    const long long repeat = 20000;
    long long a = 0, b = 0;
    double slow_ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) a = slow(items.data(), count, total, parts); });
    double fast_ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) b = fast(items.data(), count, total, parts); });

    std::cout << std::fixed << std::setprecision(2);
    std::cout << "div inside loop: " << slow_ns / (repeat * count) << " ns per element, result " << a << '\n';
    std::cout << "div before loop: " << fast_ns / (repeat * count) << " ns per element, result " << b << '\n';
    return 0;
}
