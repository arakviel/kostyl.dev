// main.cpp: консольна програма rlebox: pack і unpack для файлів
// Файл .rlb: "RLB1", контрольна сума (4 байти), розмір оригіналу (8), розмір даних (8), самі дані
#include <cstdio>
#include <cstring>
#include <fstream>
#include <iterator>
#include <vector>

#include "rlebox.h"

namespace
{
    constexpr std::size_t HeaderSize = 24;

    bool read_file(const char* path, std::vector<std::uint8_t>& data)
    {
        std::ifstream in(path, std::ios::binary);
        if (!in)
            return false;
        data.assign(std::istreambuf_iterator<char>(in), std::istreambuf_iterator<char>());
        return true;
    }

    bool write_file(const char* path, const std::uint8_t* data, std::size_t size)
    {
        std::ofstream out(path, std::ios::binary);
        out.write(reinterpret_cast<const char*>(data), static_cast<std::streamsize>(size));
        return static_cast<bool>(out);
    }

    int pack(const char* in_path, const char* out_path)
    {
        std::vector<std::uint8_t> input;
        if (!read_file(in_path, input))
        {
            std::fprintf(stderr, "cannot read %s\n", in_path);
            return 1;
        }

        // У найгіршому разі кожен байт перетворюється на пару: місткість 2n
        std::vector<std::uint8_t> packed(2 * input.size() + 1);
        PackInfo info{};
        std::int64_t size = rb_pack(input.data(), input.size(), packed.data(), packed.size(), &info);
        if (size < 0)
        {
            std::fprintf(stderr, "rb_pack returned %lld\n", static_cast<long long>(size));
            return 1;
        }

        std::vector<std::uint8_t> file(HeaderSize);
        std::memcpy(file.data(), "RLB1", 4);
        std::memcpy(file.data() + 4, &info.checksum, 4);
        std::memcpy(file.data() + 8, &info.original, 8);
        std::memcpy(file.data() + 16, &info.packed, 8);
        file.insert(file.end(), packed.begin(), packed.begin() + size);
        if (!write_file(out_path, file.data(), file.size()))
        {
            std::fprintf(stderr, "cannot write %s\n", out_path);
            return 1;
        }

        std::printf("%llu -> %llu bytes (%u.%u%%), Adler-32 %08X\n",
                    static_cast<unsigned long long>(info.original), static_cast<unsigned long long>(info.packed),
                    info.permille / 10, info.permille % 10, info.checksum);
        return 0;
    }

    int unpack(const char* in_path, const char* out_path)
    {
        std::vector<std::uint8_t> file;
        if (!read_file(in_path, file))
        {
            std::fprintf(stderr, "cannot read %s\n", in_path);
            return 1;
        }
        if (file.size() < HeaderSize || std::memcmp(file.data(), "RLB1", 4) != 0)
        {
            std::fprintf(stderr, "%s is not an rlebox file\n", in_path);
            return 1;
        }

        PackInfo info{};
        std::memcpy(&info.checksum, file.data() + 4, 4);
        std::memcpy(&info.original, file.data() + 8, 8);
        std::memcpy(&info.packed, file.data() + 16, 8);

        // Заголовок читає C++, тому й перевіряє його, перш ніж віддати числа асемблеру
        std::size_t payload = file.size() - HeaderSize;
        if (info.packed != payload || info.original > payload * 255)
        {
            std::fprintf(stderr, "header does not match the file size\n");
            return 1;
        }

        std::vector<std::uint8_t> output(info.original + 1);
        std::int64_t size = rb_unpack(file.data() + HeaderSize, payload, output.data(), info.original, &info);
        if (size == RB_ERR_SUM)
        {
            std::fprintf(stderr, "checksum mismatch: data is damaged\n");
            return 1;
        }
        if (size < 0)
        {
            std::fprintf(stderr, "decode error: code %lld\n", static_cast<long long>(size));
            return 1;
        }
        if (!write_file(out_path, output.data(), static_cast<std::size_t>(size)))
        {
            std::fprintf(stderr, "cannot write %s\n", out_path);
            return 1;
        }
        std::printf("restored %lld bytes, Adler-32 %08X matches\n", static_cast<long long>(size), info.checksum);
        return 0;
    }
}

int main(int argc, char** argv)
{
    if (argc == 4 && std::strcmp(argv[1], "pack") == 0)
        return pack(argv[2], argv[3]);
    if (argc == 4 && std::strcmp(argv[1], "unpack") == 0)
        return unpack(argv[2], argv[3]);

    std::fprintf(stderr, "usage: rlebox pack|unpack <input> <output>\n");
    return 2;
}
