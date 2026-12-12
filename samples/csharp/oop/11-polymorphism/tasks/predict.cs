Printer a = new PhotoPrinter();
LaserPrinter b = new PhotoPrinter();
ColorPrinter c = new PhotoPrinter();

a.Print();
b.Print();
c.Print();

class Printer
{
    public virtual void Print() => Console.WriteLine("Printer");
}

class LaserPrinter : Printer
{
    public override void Print() => Console.WriteLine("LaserPrinter");
}

class ColorPrinter : LaserPrinter
{
    public new virtual void Print() => Console.WriteLine("ColorPrinter");
}

class PhotoPrinter : ColorPrinter
{
    public override void Print() => Console.WriteLine("PhotoPrinter");
}
