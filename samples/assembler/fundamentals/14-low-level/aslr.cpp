// Де лежать стек, купа та код: адреси й права доступу. Запустіть кілька разів і порівняйте.
#include <cstdio>
#include <cstdlib>
#include <cstring>
#ifdef _WIN32
#include <windows.h>
#endif

extern "C" void* where_am_i();

static void show(const char* what, const void* address) {
#ifdef _WIN32
    MEMORY_BASIC_INFORMATION info;
    VirtualQuery(address, &info, sizeof info);
    const char* rights = info.Protect == PAGE_READWRITE      ? "PAGE_READWRITE"
                       : info.Protect == PAGE_EXECUTE_READ   ? "PAGE_EXECUTE_READ"
                       : info.Protect == PAGE_READONLY       ? "PAGE_READONLY"
                       : "other";
    std::printf("%-7s %p  %s\n", what, address, rights);
#else
    char line[512], rights[8] = "?";
    FILE* maps = std::fopen("/proc/self/maps", "r");
    unsigned long long target = reinterpret_cast<unsigned long long>(address);
    while (maps && std::fgets(line, sizeof line, maps)) {
        unsigned long long low, high;
        char perms[8];
        if (std::sscanf(line, "%llx-%llx %7s", &low, &high, perms) == 3 && target >= low && target < high) {
            std::strcpy(rights, perms);
            break;
        }
    }
    if (maps) std::fclose(maps);
    std::printf("%-7s %p  %s\n", what, address, rights);
#endif
}

int main() {
    int local = 0;
    void* heap = std::malloc(64);
    show("stack", &local);
    show("stack", where_am_i());
    show("heap", heap);
    show("code", reinterpret_cast<const void*>(&main));
    std::free(heap);
    return 0;
}
