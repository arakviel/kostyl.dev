// CS0236: початкове значення поля не може використовувати інші поля екземпляра
Console.WriteLine(new Box().Total());

class Box
{
    private int _width = 3;
    private int _area = _width * 2;

    public int Total() => _area;
}
