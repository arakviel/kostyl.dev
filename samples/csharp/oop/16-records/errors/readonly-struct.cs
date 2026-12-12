// readonly record struct змінити не можна
Size size = new Size(3, 4);
size.Width = 1;

readonly record struct Size(int Width, int Height);
