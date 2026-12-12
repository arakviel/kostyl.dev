// Коли тип лямбди визначити нема з чого
var twice = x => x * 2;
var mixed = (bool flag) => flag ? 1 : "два";
Func<int, int> wrong = x => "text";
