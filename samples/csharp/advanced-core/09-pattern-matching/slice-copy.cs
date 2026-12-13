// Захоплений зріз масиву чи списку є копією, а зріз span — ні
int[] array = [1, 2, 3, 4];
List<int> list = [1, 2, 3, 4];
Span<int> span = [1, 2, 3, 4];

if (array is [_, .. var fromArray, _])
{
    fromArray[0] = 100;
}

if (list is [_, .. var fromList, _])
{
    fromList[0] = 100;
}

if (span is [_, .. var fromSpan, _])
{
    fromSpan[0] = 100;
}

Console.WriteLine($"масив: {array[1]}, список: {list[1]}, span: {span[1]}");

string word = "привіт";

if (word is ['п', .. var middle, 'т'])
{
    Console.WriteLine(middle);
}
