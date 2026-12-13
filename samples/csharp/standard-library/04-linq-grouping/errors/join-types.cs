// Ключі з'єднання повинні мати один тип
int[] ids = [1, 2];
string[] codes = ["1", "2"];

var pairs =
    from id in ids
    join code in codes on id equals code
    select id;
