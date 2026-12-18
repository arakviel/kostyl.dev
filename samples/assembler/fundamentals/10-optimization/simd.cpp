#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" int sum_scalar(const int* items, long long count);
extern "C" int sum_sse(const int* items, long long count, int* lanes);
extern "C" int sum_avx2(const int* items, long long count, int* lanes);
extern "C" int has_avx2();
extern "C" void cpu_name(char* text);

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
    char name[49] = {};
    cpu_name(name);
    bool avx2 = has_avx2() != 0;
    std::cout << "CPU: " << name << '\n';
    std::cout << "AVX2: " << (avx2 ? "yes" : "no") << '\n';

    std::vector<int> demo(n);
    for (long long i = 0; i < n; ++i) demo[i] = static_cast<int>(i + 1);
    int lanes[8] = {};
    int sum = sum_sse(demo.data(), n, lanes);
    std::cout << "SSE2 lanes:";
    for (int i = 0; i < 4; ++i) std::cout << ' ' << lanes[i];
    std::cout << " | sum " << sum << '\n';
    if (avx2) {
        sum = sum_avx2(demo.data(), n, lanes);
        std::cout << "AVX2 lanes:";
        for (int x : lanes) std::cout << ' ' << x;
        std::cout << " | sum " << sum << '\n';
    }

    std::cout << std::fixed << std::setprecision(3);
    for (long long count : {4096LL, 16LL * 1024 * 1024}) {
        std::vector<int> items(count, 1);
        long long repeat = std::max(1LL, 64'000'000 / count);
        auto measure = [&](const char* title, auto action) {
            int result = 0;
            double ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) result = action(); });
            std::cout << "  " << title << ' ' << ns / (repeat * count) << " ns per element, sum " << result << '\n';
        };
        std::cout << count * 4 / 1024 << " KB:\n";
        measure("scalar", [&] { return sum_scalar(items.data(), count); });
        measure("SSE2  ", [&] { return sum_sse(items.data(), count, lanes); });
        if (avx2) measure("AVX2  ", [&] { return sum_avx2(items.data(), count, lanes); });
    }
    return 0;
}
