// notnull не приймає nullable-тип: це попередження, а не помилка
var exact = new Catalog<string>();
var loose = new Catalog<string?>();

class Catalog<TKey> where TKey : notnull
{
    private readonly Dictionary<TKey, int> _counts = [];
}
