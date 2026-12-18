#include <iostream>

extern "C" void calc(long long* page_size, long long* processors);

int main() {
    long long page_size = 0, processors = 0;
    calc(&page_size, &processors);
    std::cout << "page " << page_size << ", processors " << processors << '\n';
    return 0;
}
