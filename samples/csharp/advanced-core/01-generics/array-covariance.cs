// Масиви коваріантні, і перевірка відкладена до виконання
Dog[] dogs = [new Dog()];
Animal[] animals = dogs; // компілюється

try
{
    animals[0] = new Cat();
}
catch (ArrayTypeMismatchException error)
{
    Console.WriteLine(error.Message);
}

class Animal
{
}

class Dog : Animal
{
}

class Cat : Animal
{
}
