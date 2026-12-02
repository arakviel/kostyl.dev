// Розв'язок «Спробуйте: що не скомпілюється»
Light light = new Light();
light.color = "red";          // 1
light.brightness = 5;         // 2
light.Toggle();               // 3
light.Check();                // 4
Console.WriteLine(light.isOn); // 5

class Light
{
    public string color = "";
    int brightness;
    public bool isOn;

    public void Toggle()
    {
        isOn = !isOn;
        Check();
    }

    private void Check()
    {
        Console.WriteLine($"on = {isOn}, brightness = {brightness}");
    }
}
