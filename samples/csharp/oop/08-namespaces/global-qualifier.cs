// global:: починає пошук імені від кореня, минаючи власні однойменні типи
using App;

new Report().Print();

namespace App
{
    class Console
    {
        public static string Name = "власний клас Console";
    }

    class Report
    {
        public void Print()
        {
            global::System.Console.WriteLine(Console.Name);
        }
    }
}
