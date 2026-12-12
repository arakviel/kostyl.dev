// Записи й класи не наслідують одне одного
Console.WriteLine();

class Device;

record Phone : Device;

record Message;

class Sms : Message;
