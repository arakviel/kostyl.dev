#include <iostream>
#include <string>

extern "C" long long calc(const char* text, long long length, char symbol);

int main() {
    char symbol;
    std::string text;
    if (!(std::cin >> symbol)) return 1;
    std::cin.get();                             // пробіл після символу
    std::getline(std::cin, text);
    std::cout << calc(text.c_str(), text.size(), symbol) << '\n';
    return 0;
}
