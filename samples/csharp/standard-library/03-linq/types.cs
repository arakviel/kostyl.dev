// Оператори повертають різні класи залежно від джерела
#:property PublishAot=false

int[] array = [1, 2, 3];
List<int> list = [1, 2, 3];
IEnumerable<int> generated = Numbers();

Show("array.Where", array.Where(n => n > 1));
Show("list.Where", list.Where(n => n > 1));
Show("generated.Where", generated.Where(n => n > 1));
Show("array.Where.Select", array.Where(n => n > 1).Select(n => n * 2));
Show("array.Select", array.Select(n => n * 2));
Show("array.OrderBy", array.OrderBy(n => n));

static void Show(string title, object query) =>
    Console.WriteLine($"{title,-19} {query.GetType().Name}");

static IEnumerable<int> Numbers()
{
    yield return 1;
}
