// tests.cpp: перевірка асемблерних модулів без сторонніх бібліотек
// 1. граничні випадки з відомим результатом, порахованим уручну
// 2. порівняння з еталоном C++ на випадкових даних
// 3. сторожові байти навколо вихідного буфера: вихід за межі виявляється одразу
#include <algorithm>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <string>
#include <vector>

#include "reference.h"
#include "rlebox.h"

namespace
{
    using Bytes = std::vector<std::uint8_t>;

    int checks = 0;
    int failed = 0;

    void report(bool ok, const std::string& name)
    {
        ++checks;
        if (!ok)
            ++failed;
        std::printf("%s  %s\n", ok ? "ok  " : "FAIL", name.c_str());
    }

    Bytes bytes(std::initializer_list<int> values)
    {
        Bytes result;
        for (int v : values)
            result.push_back(static_cast<std::uint8_t>(v));
        return result;
    }

    Bytes repeat(int value, std::size_t count) { return Bytes(count, static_cast<std::uint8_t>(value)); }

    Bytes text(const char* s) { return Bytes(s, s + std::strlen(s)); }

    Bytes join(Bytes a, const Bytes& b)
    {
        a.insert(a.end(), b.begin(), b.end());
        return a;
    }

    // Вихідний буфер із сторожовими байтами 0xCD з обох боків
    struct Guarded
    {
        static constexpr std::size_t Guard = 16;
        Bytes raw;
        std::size_t cap;

        explicit Guarded(std::size_t capacity) : raw(capacity + 2 * Guard, 0xCD), cap(capacity) {}
        std::uint8_t* data() { return raw.data() + Guard; }

        bool intact() const
        {
            for (std::size_t i = 0; i < Guard; ++i)
                if (raw[i] != 0xCD || raw[Guard + cap + i] != 0xCD)
                    return false;
            return true;
        }
    };

    bool same(const Guarded& out, const Bytes& expected)
    {
        return std::equal(expected.begin(), expected.end(), out.raw.begin() + Guarded::Guard);
    }

    // Стискання: результат має збігатися і з уручну порахованим, і з еталоном
    void test_encode(const std::string& name, const Bytes& in, const Bytes& expected)
    {
        Guarded out(2 * in.size());
        std::int64_t size = rb_encode(in.data(), in.size(), out.data(), out.cap);
        bool ok = size == static_cast<std::int64_t>(expected.size()) && same(out, expected) && out.intact()
                  && ref::encode(in.data(), in.size()) == expected;
        report(ok, "encode " + name);
    }

    void test_capacity()
    {
        Bytes in = bytes({1, 1, 2, 3});   // потрібно 6 байтів: (2,1) (1,2) (1,3)
        struct Case { std::size_t cap; std::int64_t expected; } cases[] = {{6, 6}, {5, RB_ERR_SMALL}, {1, RB_ERR_SMALL}, {0, RB_ERR_SMALL}};
        for (const Case& c : cases)
        {
            Guarded out(c.cap);
            std::int64_t size = rb_encode(in.data(), in.size(), out.data(), out.cap);
            report(size == c.expected && out.intact(), "encode capacity " + std::to_string(c.cap) + " of 6");
        }
        Guarded none(0);
        report(rb_encode(in.data(), 0, none.data(), 0) == 0 && none.intact(), "encode empty input, capacity 0");
    }

    void test_decode(const std::string& name, const Bytes& stream, std::size_t cap, std::int64_t expected_size, const Bytes& expected = {})
    {
        Guarded out(cap);
        std::int64_t size = rb_decode(stream.data(), stream.size(), out.data(), out.cap);
        bool ok = size == expected_size && out.intact() && (expected_size < 0 || same(out, expected));
        report(ok, "decode " + name);
    }

    void test_adler(const std::string& name, const Bytes& in, std::uint32_t expected)
    {
        report(rb_adler32(in.data(), in.size()) == expected && ref::adler32(in.data(), in.size()) == expected, "adler32 " + name);
    }

    void test_pack()
    {
        Bytes in = join(join(repeat('a', 100), repeat('b', 50)), text("xyz"));   // 153 байти, 10 після стиснення
        Guarded out(2 * in.size());
        PackInfo info{};
        std::int64_t size = rb_pack(in.data(), in.size(), out.data(), out.cap, &info);
        report(size == 10 && info.original == 153 && info.packed == 10 && info.checksum == ref::adler32(in.data(), in.size())
                   && info.permille == 65 && out.intact(),
               "pack report (153 -> 10, 65 permille)");

        Bytes packed(out.data(), out.data() + size);
        Guarded back(in.size());
        report(rb_unpack(packed.data(), packed.size(), back.data(), back.cap, &info) == 153 && same(back, in) && back.intact(),
               "unpack restores the input");

        Bytes damaged = packed;
        damaged[1] = 'c';                                  // інший байт серії: структура потоку ціла, сума ні
        Guarded back2(in.size());
        report(rb_unpack(damaged.data(), damaged.size(), back2.data(), back2.cap, &info) == RB_ERR_SUM, "unpack detects changed data");

        PackInfo wrong = info;
        wrong.original = 154;
        Guarded back3(154);
        report(rb_unpack(packed.data(), packed.size(), back3.data(), back3.cap, &wrong) == RB_ERR_FORMAT, "unpack detects wrong size in report");

        PackInfo empty{};
        Guarded none(1);
        report(rb_pack(nullptr, 0, none.data(), 0, &empty) == 0 && empty.original == 0 && empty.permille == 0 && empty.checksum == 1,
               "pack empty input (no division by zero)");

        PackInfo small{};
        Guarded tiny(5);
        report(rb_pack(in.data(), in.size(), tiny.data(), tiny.cap, &small) == RB_ERR_SMALL && tiny.intact(), "pack reports small output buffer");
    }

    // Псевдовипадкові числа: однакова послідовність на кожній машині
    std::uint64_t state = 0x9E3779B97F4A7C15ull;
    std::uint32_t next()
    {
        state ^= state >> 12;
        state ^= state << 25;
        state ^= state >> 27;
        return static_cast<std::uint32_t>((state * 0x2545F4914F6CDD1Dull) >> 32);
    }

    // Дані з серіями різної довжини, зокрема довшими за 255
    Bytes random_input()
    {
        Bytes in;
        std::size_t segments = next() % 12;
        for (std::size_t s = 0; s < segments; ++s)
        {
            std::size_t length = (next() % 4 == 0) ? 200 + next() % 400 : 1 + next() % 6;
            in.insert(in.end(), length, static_cast<std::uint8_t>(next() % 4 == 0 ? next() : 'a' + next() % 3));
        }
        return in;
    }

    void random_rounds(int rounds)
    {
        int bad_encode = 0, bad_round = 0, bad_sum = 0, bad_decode = 0;
        for (int round = 0; round < rounds; ++round)
        {
            Bytes in = random_input();

            // 1. стискання з довільною місткістю, зокрема замалою
            std::size_t cap = next() % (2 * in.size() + 3);
            Bytes expected;
            std::int64_t want = ref::encode_to(in.data(), in.size(), expected, cap);
            Guarded out(cap);
            std::int64_t got = rb_encode(in.data(), in.size(), out.data(), out.cap);
            if (got != want || !out.intact() || (want >= 0 && !same(out, expected)))
            {
                if (bad_encode++ == 0)
                    std::printf("  first encode mismatch: round %d, n=%zu, cap=%zu, got %lld, want %lld\n", round, in.size(), cap,
                                static_cast<long long>(got), static_cast<long long>(want));
            }

            // 2. туди й назад
            Bytes packed = ref::encode(in.data(), in.size());
            Guarded back(in.size());
            std::int64_t size = rb_decode(packed.data(), packed.size(), back.data(), back.cap);
            if (size != static_cast<std::int64_t>(in.size()) || !same(back, in) || !back.intact())
                ++bad_round;

            // 3. контрольна сума
            if (rb_adler32(in.data(), in.size()) != ref::adler32(in.data(), in.size()))
                ++bad_sum;

            // 4. потік, який може бути й хибним: маленькі числа дають і нулі, і замалі буфери
            Bytes noise(next() % 24);
            for (std::uint8_t& b : noise)
                b = static_cast<std::uint8_t>(next() % 5 == 0 ? 0 : 1 + next() % 4);
            std::size_t noise_cap = next() % 40;
            Bytes decoded;
            std::int64_t want_d = ref::decode(noise.data(), noise.size(), decoded, noise_cap);
            Guarded out_d(noise_cap);
            std::int64_t got_d = rb_decode(noise.data(), noise.size(), out_d.data(), out_d.cap);
            if (got_d != want_d || !out_d.intact() || (want_d >= 0 && !same(out_d, decoded)))
                ++bad_decode;
        }
        report(bad_encode == 0, "random encode against the reference, " + std::to_string(rounds) + " rounds");
        report(bad_round == 0, "random round trip, " + std::to_string(rounds) + " rounds");
        report(bad_sum == 0, "random adler32 against the reference, " + std::to_string(rounds) + " rounds");
        report(bad_decode == 0, "random decode of arbitrary streams, " + std::to_string(rounds) + " rounds");
    }
}

int main()
{
    std::setvbuf(stdout, nullptr, _IONBF, 0);   // без буфера: вивід не пропаде, якщо асемблерний код зруйнує пам'ять
    test_encode("empty input", {}, {});
    test_encode("one byte", bytes({7}), bytes({1, 7}));
    test_encode("run of three and a single", text("AAAB"), bytes({3, 'A', 1, 'B'}));
    test_encode("255 equal bytes", repeat('A', 255), bytes({255, 'A'}));
    test_encode("256 equal bytes", repeat('A', 256), bytes({255, 'A', 1, 'A'}));
    test_encode("300 equal bytes", repeat('A', 300), bytes({255, 'A', 45, 'A'}));
    test_encode("alternating bytes (worst case)", text("ABAB"), bytes({1, 'A', 1, 'B', 1, 'A', 1, 'B'}));
    test_encode("zero bytes", repeat(0, 3), bytes({3, 0}));

    Bytes all(256);
    for (int i = 0; i < 256; ++i)
        all[i] = static_cast<std::uint8_t>(i);
    Bytes all_expected;
    for (int i = 0; i < 256; ++i)
    {
        all_expected.push_back(1);
        all_expected.push_back(static_cast<std::uint8_t>(i));
    }
    test_encode("all 256 byte values", all, all_expected);

    test_capacity();

    test_decode("empty stream", {}, 0, 0);
    test_decode("run of three and a single", bytes({3, 'A', 1, 'B'}), 4, 4, text("AAAB"));
    test_decode("odd length", bytes({3}), 8, RB_ERR_FORMAT);
    test_decode("zero count", bytes({0, 'A'}), 8, RB_ERR_FORMAT);
    test_decode("output too small", bytes({5, 'A'}), 4, RB_ERR_SMALL);
    test_decode("exact capacity", bytes({5, 'A'}), 5, 5, repeat('A', 5));

    test_adler("empty input", {}, 1);
    test_adler("Wikipedia", text("Wikipedia"), 0x11E60398);
    test_adler("100000 bytes of 0xFF", repeat(0xFF, 100000), 0x149A302Cu);

    test_pack();
    random_rounds(20000);

    std::printf("checks: %d, failed: %d\n", checks, failed);
    return failed == 0 ? 0 : 1;
}
