// runs_test.cpp: перевірка rb_count_runs за еталоном: кількість серій дорівнює половині довжини rb_encode
#include <cstdio>
#include <vector>

#include "../reference.h"

extern "C" std::int64_t rb_count_runs(const std::uint8_t* src, std::uint64_t n);

namespace
{
    int failed = 0;

    void check(const char* name, const std::vector<std::uint8_t>& in)
    {
        std::int64_t got = rb_count_runs(in.data(), in.size());
        std::int64_t want = static_cast<std::int64_t>(ref::encode(in.data(), in.size()).size() / 2);
        std::printf("%s  %-22s runs %lld (reference %lld)\n", got == want ? "ok  " : "FAIL", name, static_cast<long long>(got),
                    static_cast<long long>(want));
        if (got != want)
            ++failed;
    }
}

int main()
{
    check("empty", {});
    check("one byte", {7});
    check("AAAB", {'A', 'A', 'A', 'B'});
    check("255 equal bytes", std::vector<std::uint8_t>(255, 'A'));
    check("256 equal bytes", std::vector<std::uint8_t>(256, 'A'));
    check("1000 equal bytes", std::vector<std::uint8_t>(1000, 0));
    check("alternating", {'A', 'B', 'A', 'B', 'A', 'B'});

    std::uint64_t state = 12345;
    for (int round = 0; round < 1000; ++round)
    {
        std::vector<std::uint8_t> in;
        for (int s = 0; s < 10; ++s)
        {
            state = state * 6364136223846793005ull + 1442695040888963407ull;
            in.insert(in.end(), 1 + (state >> 33) % 300, static_cast<std::uint8_t>(state >> 60));
        }
        if (rb_count_runs(in.data(), in.size()) != static_cast<std::int64_t>(ref::encode(in.data(), in.size()).size() / 2))
            ++failed;
    }
    std::printf("random: 1000 rounds, failed in total: %d\n", failed);
    return failed == 0 ? 0 : 1;
}
