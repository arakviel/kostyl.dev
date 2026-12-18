#include <iostream>
#include <string>

extern "C" long long calc(const char* text);

int main() {
    std::string line;
    if (!std::getline(std::cin, line)) return 1;
    std::cout << calc(line.c_str()) << '\n';
    return 0;
}
