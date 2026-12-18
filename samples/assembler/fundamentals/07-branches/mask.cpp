#include <iostream>
#include <string>

extern "C" void calc(char* text);

int main() {
    std::string line;
    if (!std::getline(std::cin, line)) return 1;
    calc(&line[0]);                 // функція змінює символи рядка
    std::cout << line << '\n';
    return 0;
}
