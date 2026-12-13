// Ліворуч від equals — змінна з from, праворуч — змінна з join
int[] first = [1, 2];
int[] second = [2, 3];

var pairs =
    from a in first
    join b in second on b equals a
    select a;
