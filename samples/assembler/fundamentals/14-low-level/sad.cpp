// Пошук блока в еталонному рядку пікселів за мінімальною сумою модулів різниць (SAD).
#include <cstdint>
#include <cstdio>
#include <cstdlib>

extern "C" unsigned sad16(const std::uint8_t* a, const std::uint8_t* b);

static unsigned sad16_cpp(const std::uint8_t* a, const std::uint8_t* b) {
    unsigned sum = 0;
    for (int i = 0; i < 16; ++i) sum += std::abs(a[i] - b[i]);
    return sum;
}

int main() {
    std::uint8_t reference[64];
    unsigned seed = 12345;
    for (auto& pixel : reference) {             // детермінована «картинка»
        seed = seed * 1103515245u + 12345u;
        pixel = static_cast<std::uint8_t>(seed >> 16);
    }
    std::uint8_t block[16];                     // фрагмент еталона з трохи зміненими пікселями
    for (int i = 0; i < 16; ++i) block[i] = reference[27 + i];
    block[3] += 2;
    block[10] -= 3;

    unsigned best = ~0u;
    int best_offset = -1;
    bool same_as_cpp = true;
    for (int offset = 0; offset <= 48; ++offset) {
        unsigned fast = sad16(block, reference + offset);
        same_as_cpp = same_as_cpp && fast == sad16_cpp(block, reference + offset);
        if (fast < best) { best = fast; best_offset = offset; }
    }
    std::printf("best offset %d, SAD %u\n", best_offset, best);
    std::printf("all 49 positions match the C++ version: %s\n", same_as_cpp ? "yes" : "no");
    return 0;
}
