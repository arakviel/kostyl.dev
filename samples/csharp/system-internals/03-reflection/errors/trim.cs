// Без PublishAot=false компілятор попереджає: trimming може прибрати члени
Print(typeof(string));

static void Print(Type type)
{
    Console.WriteLine(type.GetMethods().Length);
}
