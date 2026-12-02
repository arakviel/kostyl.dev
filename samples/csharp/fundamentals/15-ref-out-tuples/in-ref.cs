// Поглиблений розділ: in — параметр за посиланням лише для читання
(double X, double Y, double Z) v = (3, 4, 12);
Console.WriteLine($"Length(in v) = {Length(in v)}");
Console.WriteLine($"Length(v)    = {Length(v)}");

static double Length(in (double X, double Y, double Z) v) =>
    Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z);
