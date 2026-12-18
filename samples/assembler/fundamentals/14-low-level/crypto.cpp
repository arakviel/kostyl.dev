// Перевірка криптографічних функцій: еталонні значення з RFC 8439 та підрахунок перевірених байтів.
#include <cstdint>
#include <cstdio>
#include <cstring>

extern "C" void quarter_round(std::uint32_t* s);
extern "C" int compare_early(const std::uint8_t* a, const std::uint8_t* b, std::size_t n, std::size_t* examined);
extern "C" int ct_equal(const std::uint8_t* a, const std::uint8_t* b, std::size_t n);

static std::uint32_t rotl(std::uint32_t x, int n) { return (x << n) | (x >> (32 - n)); }

static void quarter_round_cpp(std::uint32_t* s) {       // той самий алгоритм мовою C++
    std::uint32_t &a = s[0], &b = s[1], &c = s[2], &d = s[3];
    a += b; d ^= a; d = rotl(d, 16);
    c += d; b ^= c; b = rotl(b, 12);
    a += b; d ^= a; d = rotl(d, 8);
    c += d; b ^= c; b = rotl(b, 7);
}

int main() {
    // Тестовий вектор із розділу 2.1.1 RFC 8439
    std::uint32_t s[4] = {0x11111111, 0x01020304, 0x9b8d6f43, 0x01234567};
    std::uint32_t expected[4] = {0xea2a92f4, 0xcb1cf8ce, 0x4581472e, 0x5881c4bb};
    std::uint32_t reference[4] = {s[0], s[1], s[2], s[3]};
    quarter_round(s);
    quarter_round_cpp(reference);
    std::printf("quarter round: a=%08x b=%08x c=%08x d=%08x\n", s[0], s[1], s[2], s[3]);
    std::printf("matches RFC 8439: %s, matches C++: %s\n",
                std::memcmp(s, expected, sizeof s) == 0 ? "yes" : "no",
                std::memcmp(s, reference, sizeof s) == 0 ? "yes" : "no");

    // Порівняння з «секретом»: скільки байтів перевірила кожна функція
    const std::uint8_t secret[8] = {'S', '3', 'C', 'R', 'E', 'T', '0', '1'};
    const char* guesses[] = {"XXXXXXXX", "S3XXXXXX", "S3CRETXX", "S3CRET01"};
    std::printf("\n");
    for (const char* guess : guesses) {
        std::size_t examined = 0;
        int early = compare_early(secret, reinterpret_cast<const std::uint8_t*>(guess), 8, &examined);
        int constant = ct_equal(secret, reinterpret_cast<const std::uint8_t*>(guess), 8);
        std::printf("guess %s: compare_early equal=%d, read %zu byte(s); ct_equal equal=%d\n", guess, early,
                    examined, constant);
    }
    return 0;
}
