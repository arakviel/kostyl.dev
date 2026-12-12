// Список собак — не список тварин
List<Dog> dogs = [new Dog()];
List<Animal> animals = dogs;

class Animal
{
}

class Dog : Animal
{
}
