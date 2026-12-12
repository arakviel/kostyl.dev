// CS0273 і CS0274: правила модифікаторів доступу в accessor-ах
class Settings
{
    private int Port { get; public set; }

    public string Host { private get; private set; } = "";
}
