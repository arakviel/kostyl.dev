// Компілює compiler/sum.cpp з різними опціями, показує асемблерний код і вимірює час.
// Запускати з папки прикладу (там, де лежить папка compiler).
#include <cstdlib>
#include <fstream>
#include <iostream>
#include <string>

extern "C" int hand_sum(const int* items, long long count);

void run(const std::string& command) {
    std::cout.flush();
    if (std::system(command.c_str()) != 0) std::cout << "failed: " << command << std::endl;
}

#ifdef _WIN32
// з лістингу MSVC лишає тільки код функцій
void show(const std::string& file) {
    std::ifstream listing(file);
    bool inside = false;
    for (std::string line; std::getline(listing, line);) {
        if (line.find("PROC") != std::string::npos) inside = true;    // між назвою і PROC буває tab
        if (inside && !line.empty() && line[0] != ';') std::cerr << line << '\n';
        if (line.find("ENDP") != std::string::npos) inside = false;
    }
}
#endif

int main() {
    std::string dir;
    if (const char* workspace = std::getenv("GITHUB_WORKSPACE"))
        dir = std::string(workspace) + "/samples/fundamentals/10-optimization/";
    std::string source = "\"" + dir + "compiler/sum.cpp\"";
    std::string bench = "\"" + dir + "compiler/bench.cpp\"";
    volatile bool use_asm = false;                  // щоб лінкер узяв hand_sum із compare.asm
    if (use_asm) std::cout << hand_sum(nullptr, 0);

#ifdef _WIN32
    std::cerr << "=== cl /O2 /FA sum.cpp" << std::endl;
    run("cl /nologo /c /O2 /FA /Fasum.asm /Fosum-list.obj " + source + " >nul");
    show("sum.asm");
    for (std::string options : {"/Od", "/O2", "/O2 /arch:AVX2"}) {
        std::cerr << "=== bench cl " << options << std::endl;
        run("cl /nologo /c /EHsc /O2 /Fobench.obj " + bench + " >nul");
        run("cl /nologo /c " + options + " /Fosum.obj " + source + " >nul");
        run("cl /nologo bench.obj sum.obj compare.asm.obj /Fe:bench.exe >nul");
        run("bench.exe 1>&2");
    }
#else
    for (std::string options : {"-O0", "-O2", "-O3", "-O3 -mavx2"}) {
        std::cout << "=== g++ " << options << " sum.cpp" << std::endl;
        run("g++ " + options + " -S -masm=intel -fno-asynchronous-unwind-tables -fcf-protection=none -o - " + source +
            " | grep -v -E '^\\s+\\.(file|text|p2align|globl|type|size|ident|section|intel_syntax|att_syntax)|\\.cfi_|^\\.LF' ");
    }
    for (std::string options : {"-O0", "-O2", "-O3", "-O3 -mavx2"}) {
        std::cout << "=== bench g++ " << options << std::endl;
        run("g++ -O2 -c -o bench.o " + bench);
        run("g++ " + options + " -c -o sum.o " + source);
        run("g++ bench.o sum.o compare.o -o bench && ./bench");
    }
    std::cout << "=== gprof" << std::endl;
    run("g++ -O1 -pg -o profile \"" + dir + "compiler/profile.cpp\" && ./profile && gprof -b -p profile gmon.out");
#endif
    return 0;
}
