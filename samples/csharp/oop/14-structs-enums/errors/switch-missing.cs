Console.WriteLine(Describe(Light.Yellow));

string Describe(Light light) => light switch
{
    Light.Red => "стій",
    Light.Green => "іди"
};

enum Light
{
    Red,
    Yellow,
    Green
}
