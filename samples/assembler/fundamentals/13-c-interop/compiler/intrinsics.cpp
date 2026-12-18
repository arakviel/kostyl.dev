// Що компілятор робить з інтринсиками: g++ -O2 -S -masm=intel intrinsics.cpp
#include <immintrin.h>

extern "C" void add4(const int* a, const int* b, int* r) {
    __m128i va = _mm_loadu_si128(reinterpret_cast<const __m128i*>(a));
    __m128i vb = _mm_loadu_si128(reinterpret_cast<const __m128i*>(b));
    _mm_storeu_si128(reinterpret_cast<__m128i*>(r), _mm_add_epi32(va, vb));
}

extern "C" unsigned long long bswap(unsigned long long x) {
    return __builtin_bswap64(x);
}

extern "C" unsigned long long mulhi(unsigned long long a, unsigned long long b) {
    return static_cast<unsigned long long>((static_cast<unsigned __int128>(a) * b) >> 64);
}

extern "C" int ones(unsigned long long x) {
    return __builtin_popcountll(x);
}
