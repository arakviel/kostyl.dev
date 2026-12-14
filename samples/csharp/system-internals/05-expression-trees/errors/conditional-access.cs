// Новіші конструкції мови в дереві заборонені
using System.Linq.Expressions;

Expression<Func<string?, int?>> length = s => s?.Length;
Expression<Func<object, bool>> check = o => o is string { Length: > 0 };

Console.WriteLine($"{length} {check}");
