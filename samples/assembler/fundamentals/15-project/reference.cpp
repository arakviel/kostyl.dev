// reference.cpp: прості реалізації без хитрощів; за ними перевіряють асемблер
#include "reference.h"
#include "rlebox.h"

namespace ref
{
    std::vector<std::uint8_t> encode(const std::uint8_t* src, std::size_t n)
    {
        std::vector<std::uint8_t> out;
        std::size_t i = 0;
        while (i < n)
        {
            std::size_t run = 1;
            while (i + run < n && run < 255 && src[i + run] == src[i])
                ++run;
            out.push_back(static_cast<std::uint8_t>(run));
            out.push_back(src[i]);
            i += run;
        }
        return out;
    }

    std::int64_t encode_to(const std::uint8_t* src, std::size_t n, std::vector<std::uint8_t>& out, std::size_t cap)
    {
        out = encode(src, n);
        if (out.size() > cap)
            return RB_ERR_SMALL;
        return static_cast<std::int64_t>(out.size());
    }

    std::int64_t decode(const std::uint8_t* src, std::size_t n, std::vector<std::uint8_t>& out, std::size_t cap)
    {
        out.clear();
        if (n % 2 != 0)
            return RB_ERR_FORMAT;
        for (std::size_t i = 0; i < n; i += 2)
        {
            std::size_t count = src[i];
            if (count == 0)
                return RB_ERR_FORMAT;
            if (count > cap - out.size())
                return RB_ERR_SMALL;
            out.insert(out.end(), count, src[i + 1]);
        }
        return static_cast<std::int64_t>(out.size());
    }

    std::uint32_t adler32(const std::uint8_t* data, std::size_t n)
    {
        std::uint32_t a = 1, b = 0;
        for (std::size_t i = 0; i < n; ++i)
        {
            a = (a + data[i]) % 65521;
            b = (b + a) % 65521;
        }
        return (b << 16) | a;
    }
}
