// Дві співпрограми на ARM64: той самий принцип, що в coro.cpp для x86-64.
#include <cstdint>
#include <cstdio>

struct Context {
    void* sp;
};

extern "C" void switch_context(Context* from, Context* to);

constexpr int STACK_SIZE = 64 * 1024;
constexpr int FRAME_WORDS = 160 / 8;        // x19-x30 і d8-d15
constexpr int LR_SLOT = 11;                 // x30 лежить за зміщенням 88 байтів

struct Coroutine {
    Context context;
    const char* name;
    bool finished;
    alignas(16) unsigned char stack[STACK_SIZE];
};

static Context scheduler;
static Coroutine* current;

static void body() {
    for (int step = 1; step <= 3; ++step) {
        std::printf("%s: step %d\n", current->name, step);
        switch_context(&current->context, &scheduler);
    }
    std::printf("%s: finished\n", current->name);
    current->finished = true;
    switch_context(&current->context, &scheduler);
}

static void prepare(Coroutine& c, const char* name) {
    c.name = name;
    c.finished = false;
    auto top = reinterpret_cast<std::uintptr_t>(c.stack + STACK_SIZE) & ~std::uintptr_t{15};
    auto** frame = reinterpret_cast<void**>(top) - FRAME_WORDS;     // 160 байтів, кратно 16
    for (int i = 0; i < FRAME_WORDS; ++i) frame[i] = nullptr;
    frame[LR_SLOT] = reinterpret_cast<void*>(&body);                 // ret перейде сюди
    c.context.sp = frame;
}

int main() {
    static Coroutine a, b;
    prepare(a, "A");
    prepare(b, "B");
    Coroutine* all[] = {&a, &b};
    int alive = 2;
    while (alive > 0) {
        for (Coroutine* c : all) {
            if (c->finished) continue;
            current = c;
            switch_context(&scheduler, &c->context);
            if (c->finished) --alive;
        }
    }
    std::puts("scheduler: all coroutines finished");
}
