#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <random>
#include <vector>

extern "C" long long linear(const long long* items, long long count, long long key);
extern "C" long long binary(const long long* items, long long count, long long key);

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
    long long n, lookups;
    if (!(std::cin >> n >> lookups) || n < 1 || lookups < 1) return 1;
    std::vector<long long> items(n);
    for (long long i = 0; i < n; ++i) items[i] = 2 * i;      // відсортований масив
    std::mt19937 random(1);
    std::vector<long long> keys(lookups);
    for (auto& key : keys) key = items[random() % n];

    long long slow = 0, fast = 0;
    double slow_ns = best_ns([&] { slow = 0; for (auto k : keys) slow += linear(items.data(), n, k); });
    double fast_ns = best_ns([&] { fast = 0; for (auto k : keys) fast += binary(items.data(), n, k); });

    std::cout << std::fixed << std::setprecision(0);
    std::cout << "linear: " << slow_ns / lookups << " ns per lookup\n";
    std::cout << "binary: " << fast_ns / lookups << " ns per lookup\n";
    std::cout << "same answers: " << (slow == fast ? "yes" : "NO") << '\n';
    return 0;
}
