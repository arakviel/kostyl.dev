#include <cstddef>
#include <iostream>

struct Student {
    char letter;
    int age;
    long long points;
    short year;
};

extern "C" long long calc(Student* s);

int main() {
    Student s{};
    if (!(std::cin >> s.age >> s.points >> s.year)) return 1;
    s.letter = 'A';
    std::cout << "offsets " << offsetof(Student, letter) << ' ' << offsetof(Student, age) << ' '
              << offsetof(Student, points) << ' ' << offsetof(Student, year)
              << ", size " << sizeof(Student) << '\n';
    long long result = calc(&s);
    std::cout << result << ' ' << s.letter << '\n';
    return 0;
}
