#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" long long sum_plain(const long long* items, long long count);
extern "C" long long sum_unrolled(const long long* items, long long count);
extern "C" long long sum_four(const long long* items, long long count);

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
    long long count;                                    // кратна 4
    std::cout << std::fixed << std::setprecision(3);
    while (std::cin >> count) {
        std::vector<long long> items(count, 1);
        long long repeat = std::max(1LL, 64'000'000 / count);
        std::cout << count * 8 / 1024 << " KB:\n";
        const struct { const char* name; long long (*sum)(const long long*, long long); } variants[] = {
            {"plain   ", sum_plain}, {"unrolled", sum_unrolled}, {"four    ", sum_four}};
        for (auto v : variants) {
            long long result = 0;
            double ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) result = v.sum(items.data(), count); });
            std::cout << "  " << v.name << ' ' << ns / (repeat * count) << " ns per element, sum " << result << '\n';
        }
    }
    return 0;
}
