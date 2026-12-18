#include <iostream>

extern "C" long long calc();            // адреса самої функції calc
extern "C" long long data_address();    // адреса змінної із секції даних
extern "C" long long stack_address();   // значення RSP усередині функції

int main() {
    int run;
    if (!(std::cin >> run)) return 1;
    int* heap = new int(7);
    std::cout << std::hex
              << "code  " << calc() << '\n'
              << "data  " << data_address() << '\n'
              << "heap  " << reinterpret_cast<long long>(heap) << '\n'
              << "stack " << stack_address() << '\n';
    delete heap;
    return 0;
}
