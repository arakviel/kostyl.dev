// bool? не є умовою: if і && вимагають bool
bool? accepted = null;
if (accepted)
{
    Console.WriteLine("так");
}

Console.WriteLine(accepted && true);
