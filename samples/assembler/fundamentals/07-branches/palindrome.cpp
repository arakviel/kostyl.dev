#include <iostream>
#include <string>

extern "C" long long calc(const char* text, long long length);

int main() {
    std::string text;
    if (!std::getline(std::cin, text)) return 1;
    std::cout << calc(text.c_str(), text.size()) << '\n';
    return 0;
}
