// rlebox.h: інтерфейс асемблерних модулів проєкту rlebox (стиснення серій RLE)
#ifndef RLEBOX_H
#define RLEBOX_H

#include <cstddef>
#include <cstdint>

// Коди помилок: функції повертають від'ємне число замість розміру
enum
{
    RB_ERR_SMALL  = -1,   // вихідний буфер замалий
    RB_ERR_FORMAT = -2,   // стиснені дані пошкоджено
    RB_ERR_SUM    = -3    // контрольна сума не збігається
};

// Звіт про стиснення. Розкладку знають і C++, і асемблер: зміщення полів
// записано в обох асемблерних модулях як константи, тому тут їх перевіряє компілятор
struct PackInfo
{
    std::uint64_t original;   // зміщення 0:  розмір вхідних даних
    std::uint64_t packed;     // зміщення 8:  розмір стиснених даних
    std::uint32_t checksum;   // зміщення 16: Adler-32 вхідних даних
    std::uint32_t permille;   // зміщення 20: packed * 1000 / original; для порожніх даних 0
};

static_assert(sizeof(PackInfo) == 24, "розмір PackInfo не збігається з асемблерним кодом");
static_assert(offsetof(PackInfo, original) == 0, "зміщення original");
static_assert(offsetof(PackInfo, packed) == 8, "зміщення packed");
static_assert(offsetof(PackInfo, checksum) == 16, "зміщення checksum");
static_assert(offsetof(PackInfo, permille) == 20, "зміщення permille");

extern "C"
{
    // Модуль rle.asm
    std::int64_t rb_encode(const std::uint8_t* src, std::uint64_t n, std::uint8_t* dst, std::uint64_t cap);
    std::int64_t rb_decode(const std::uint8_t* src, std::uint64_t n, std::uint8_t* dst, std::uint64_t cap);

    // Модуль adler.asm
    std::uint32_t rb_adler32(const std::uint8_t* data, std::uint64_t n);

    // Модуль pack.asm: поєднує два попередні, заповнює або перевіряє PackInfo
    std::int64_t rb_pack(const std::uint8_t* src, std::uint64_t n, std::uint8_t* dst, std::uint64_t cap, PackInfo* info);
    std::int64_t rb_unpack(const std::uint8_t* src, std::uint64_t n, std::uint8_t* dst, std::uint64_t cap, const PackInfo* info);
}

#endif
