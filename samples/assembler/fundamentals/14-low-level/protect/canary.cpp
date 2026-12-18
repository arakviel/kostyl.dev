// Захист стека: канарка між локальним буфером і службовими даними кадру.
// Буфер переповнюється лише буквами "A" і лише показує спрацювання захисту.
#include <cstdio>
#include <cstring>

__attribute__((noinline)) void copy_name(const char* name) {
    char buffer[8];
    std::strcpy(buffer, name);              // немає перевірки довжини
    std::printf("hello, %s\n", buffer);
}

int main() {
    std::setvbuf(stdout, nullptr, _IONBF, 0);   // вивід без буфера: бачимо все до аварії
    copy_name("Ada");                       // вміщується в 8 байтів
    copy_name("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");   // 32 байти
    std::puts("не буде надруковано");
    return 0;
}
