// Вираз запиту повинен закінчуватися select або group
int[] numbers = [1, 2, 3];

var even =
    from n in numbers
    where n % 2 == 0;
