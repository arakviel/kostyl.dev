// Запит — не список: без ToList присвоєння не працює
int[] numbers = [1, 2, 3];

List<int> even = numbers.Where(n => n % 2 == 0);
