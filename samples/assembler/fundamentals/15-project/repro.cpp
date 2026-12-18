// repro.cpp: мінімальні програми для двох типових помилок асемблерного коду
//   repro overrun   rb_encode: для даних потрібно 6 байтів, а місткість 4
//   repro pack      rb_pack: звіт про стиснення восьми байтів
//   repro heap      те саме, що overrun, але буфер у купі (для AddressSanitizer)
//   repro heap-cpp  такий самий вихід за межі буфера в купі, але в коді C++
#include <cstdio>
#include <cstring>

#include "rlebox.h"

// Глобальна змінна: адресу видно в дебагері за іменем, а сторожові байти лежать одразу за даними
struct Box
{
    std::uint8_t data[4];
    std::uint8_t guard[4];
};

Box box;

int main(int argc, char** argv)
{
    std::setvbuf(stdout, nullptr, _IONBF, 0);
    if (argc == 2 && std::strcmp(argv[1], "overrun") == 0)
    {
        std::memset(box.guard, 0xCD, sizeof box.guard);
        const std::uint8_t input[] = {'A', 'A', 'B', 'B', 'C', 'C'};
        long long result = rb_encode(input, sizeof input, box.data, sizeof box.data);
        std::printf("result %lld, guard %02X %02X %02X %02X\n", result, box.guard[0], box.guard[1], box.guard[2], box.guard[3]);
        return 0;
    }
    if (argc == 2 && std::strcmp(argv[1], "pack") == 0)
    {
        const std::uint8_t input[] = {'a', 'a', 'a', 'a', 'b', 'b', 'b', 'b'};
        std::uint8_t output[16];
        PackInfo info{};
        long long result = rb_pack(input, sizeof input, output, sizeof output, &info);
        std::printf("result %lld, original %llu, packed %llu, checksum %08X, permille %u\n", result,
                    static_cast<unsigned long long>(info.original), static_cast<unsigned long long>(info.packed), info.checksum,
                    info.permille);
        return 0;
    }
    if (argc == 2 && std::strcmp(argv[1], "heap") == 0)
    {
        std::uint8_t* out = new std::uint8_t[4];
        const std::uint8_t input[] = {'A', 'A', 'B', 'B', 'C', 'C'};
        long long result = rb_encode(input, sizeof input, out, 4);
        std::printf("result %lld\n", result);
        delete[] out;
        return 0;
    }
    if (argc == 2 && std::strcmp(argv[1], "heap-cpp") == 0)
    {
        std::uint8_t* out = new std::uint8_t[4];
        for (int i = 0; i < 6; ++i)
            out[i] = static_cast<std::uint8_t>(i);
        std::printf("written 6 bytes\n");
        delete[] out;
        return 0;
    }
    std::fprintf(stderr, "usage: repro overrun|pack|heap|heap-cpp\n");
    return 2;
}
