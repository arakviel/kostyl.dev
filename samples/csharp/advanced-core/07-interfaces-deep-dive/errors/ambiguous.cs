// Інтерфейс, складений з двох, не знає, який Run викликати
IRobot robot = new Robot();
robot.Run();

interface IRunner
{
    void Run();
}

interface IProgram
{
    void Run();
}

interface IRobot : IRunner, IProgram;

class Robot : IRobot
{
    public void Run() { }
}
