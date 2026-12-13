// Після into змінна s вже недоступна
string[] words = ["кіт", "кит"];

var groups =
    from s in words
    group s by s.Length into g
    select $"{g.Key}: {s}";
