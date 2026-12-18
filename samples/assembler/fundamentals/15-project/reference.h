// reference.h: еталонні реалізації на C++ для порівняння з асемблерними
#ifndef REFERENCE_H
#define REFERENCE_H

#include <cstddef>
#include <cstdint>
#include <vector>

namespace ref
{
    // Серії RLE: пари (кількість 1..255, байт)
    std::vector<std::uint8_t> encode(const std::uint8_t* src, std::size_t n);

    // Те саме, що rb_encode, разом із перевіркою місткості: розмір або RB_ERR_SMALL
    std::int64_t encode_to(const std::uint8_t* src, std::size_t n, std::vector<std::uint8_t>& out, std::size_t cap);

    // Розмір результату або код помилки; порядок перевірок такий самий, як в асемблері
    std::int64_t decode(const std::uint8_t* src, std::size_t n, std::vector<std::uint8_t>& out, std::size_t cap);

    std::uint32_t adler32(const std::uint8_t* data, std::size_t n);
}

#endif
