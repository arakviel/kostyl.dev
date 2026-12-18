// Співпрограми в режимі користувача: кожна має власний стек,
// а між ними перемикає асемблерна функція switch_context.
#include <cstdint>
#include <cstdio>

struct Context {
    void* sp;                               // збережений RSP призупиненої співпрограми
};

extern "C" void switch_context(Context* from, Context* to);

#ifdef _WIN32
constexpr int SAVED_BYTES = 8 * 8 + 10 * 16;    // 8 регістрів і xmm6-xmm15
#else
constexpr int SAVED_BYTES = 6 * 8;              // rbx, rbp, r12-r15
#endif
constexpr int STACK_SIZE = 64 * 1024;

struct Coroutine {
    Context context;
    const char* name;
    bool finished;
    alignas(16) unsigned char stack[STACK_SIZE];
};

static Context scheduler;                   // стан головної програми
static Coroutine* current;                  // яка співпрограма виконується зараз

static void yield() {
    switch_context(&current->context, &scheduler);
}

static void body() {                        // тіло обох співпрограм
    Coroutine* self = current;
    for (int step = 1; step <= 3; ++step) {
        int local = step;
        bool own_stack = reinterpret_cast<unsigned char*>(&local) >= self->stack &&
                         reinterpret_cast<unsigned char*>(&local) < self->stack + STACK_SIZE;
        std::printf("%s: step %d, local variable on its own stack: %s\n", self->name, step,
                    own_stack ? "yes" : "no");
        yield();                            // віддати процесор і дочекатися своєї черги
    }
    std::printf("%s: finished\n", self->name);
    self->finished = true;
    yield();                                // сюди керування вже не повертається
}

// Готує стек так, ніби switch_context уже виконувалася й зберегла регістри
static void prepare(Coroutine& c, const char* name) {
    c.name = name;
    c.finished = false;
    auto top = reinterpret_cast<std::uintptr_t>(c.stack + STACK_SIZE - 64) & ~std::uintptr_t{15};
    auto** slot = reinterpret_cast<void**>(top);
    *--slot = nullptr;                      // «адреса повернення» для body: сюди body не повертається
    *--slot = reinterpret_cast<void*>(&body);   // її зніме ret у switch_context
    for (int i = 0; i < SAVED_BYTES / 8; ++i)
        *--slot = nullptr;                  // регістри, які switch_context зніме зі стека
    c.context.sp = slot;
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
    return 0;
}
