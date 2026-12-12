// Без обмежень про T відомо лише те, що це object
static bool Bigger<T>(T a, T b) => a > b;

static bool Same<T>(T a, T b) => a == b;

static void Rename<T>(T item) => item.Name = "інше";

static T Make<T>() => new T();

static T Nothing<T>() => null;
