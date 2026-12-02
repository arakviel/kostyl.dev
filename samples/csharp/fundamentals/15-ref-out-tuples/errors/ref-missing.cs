int a = 1, b = 2;
Swap(a, b);

static void Swap(ref int x, ref int y) => (x, y) = (y, x);
