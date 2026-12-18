#include <iostream>
#ifdef _MSC_VER
#include <intrin.h>
#else
#include <immintrin.h>
#endif

extern "C" void add4_asm(const int* a, const int* b, int* r);
extern "C" unsigned long long bswap_asm(unsigned long long x);
extern "C" unsigned long long mulhi_asm(unsigned long long a, unsigned long long b);

// чотири додавання int однією інструкцією paddd
static void add4(const int* a, const int* b, int* r) {
    __m128i va = _mm_loadu_si128(reinterpret_cast<const __m128i*>(a));
    __m128i vb = _mm_loadu_si128(reinterpret_cast<const __m128i*>(b));
    _mm_storeu_si128(reinterpret_cast<__m128i*>(r), _mm_add_epi32(va, vb));
}

// порядок байтів навпаки: інструкція bswap
static unsigned long long bswap(unsigned long long x) {
#ifdef _MSC_VER
    return _byteswap_uint64(x);
#else
    return __builtin_bswap64(x);
#endif
}

// старші 64 біти добутку: інструкція mul
static unsigned long long mulhi(unsigned long long a, unsigned long long b) {
#ifdef _MSC_VER
    return __umulh(a, b);
#else
    return static_cast<unsigned long long>((static_cast<unsigned __int128>(a) * b) >> 64);
#endif
}

int main() {
    const int a[4] = {1, 2, 3, 4};
    const int b[4] = {10, 20, 30, 40};
    int r1[4], r2[4];
    add4(a, b, r1);
    add4_asm(a, b, r2);
    std::cout << "add4   " << r1[0] << ' ' << r1[1] << ' ' << r1[2] << ' ' << r1[3]
              << " | asm " << r2[0] << ' ' << r2[1] << ' ' << r2[2] << ' ' << r2[3] << '\n';

    const unsigned long long x = 0x1122334455667788ULL;
    const unsigned long long y = 0xFEDCBA9876543210ULL;
    std::cout << std::hex;
    std::cout << "bswap  " << bswap(x) << " | asm " << bswap_asm(x) << '\n';
    std::cout << "mulhi  " << mulhi(x, y) << " | asm " << mulhi_asm(x, y) << '\n';
    return 0;
}
