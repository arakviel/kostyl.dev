// Практичне завдання 2: спільне посилання і поверхова копія
Owner olena = new Owner();
olena.name = "Олена";

Pet cat = new Pet();
cat.name = "Мурка";
olena.pet = cat;

Owner shallow = ShallowCopy(olena);
shallow.name = "Копія";
shallow.pet!.name = "Барсик";                  // змінює і оригінал: Pet спільний
Console.WriteLine($"оригінал: {olena.name} з {olena.pet.name}");
Console.WriteLine($"поверхова копія: {shallow.name} з {shallow.pet.name}");

Owner deep = DeepCopy(olena);
deep.pet!.name = "Рекс";                       // оригінал не зачеплено
Console.WriteLine($"оригінал після глибокої копії: {olena.name} з {olena.pet.name}");
Console.WriteLine($"глибока копія: {deep.name} з {deep.pet.name}");
Console.WriteLine($"Pet спільний у поверхової копії: {ReferenceEquals(olena.pet, shallow.pet)}, у глибокої: {ReferenceEquals(olena.pet, deep.pet)}");

static Owner ShallowCopy(Owner o)
{
    Owner r = new Owner();
    r.name = o.name;
    r.pet = o.pet;                              // копіюється посилання
    return r;
}

static Owner DeepCopy(Owner o)
{
    Owner r = new Owner();
    r.name = o.name;
    if (o.pet is not null)
    {
        r.pet = new Pet();
        r.pet.name = o.pet.name;                // створюється новий об'єкт
    }
    return r;
}

class Pet
{
    public string name = "";
}

class Owner
{
    public string name = "";
    public Pet? pet;
}
