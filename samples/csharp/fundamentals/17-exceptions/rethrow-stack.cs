#:property PublishAot=false

using System.Diagnostics;

// throw; зберігає стек, throw ex; скидає його: стек починається з місця throw ex
Console.WriteLine("throw;   -> " + Demo.Frames(Demo.Run(rethrowSameObject: true)));
Console.WriteLine("throw ex -> " + Demo.Frames(Demo.Run(rethrowSameObject: false)));

static class Demo
{
    public static Exception Run(bool rethrowSameObject)
    {
        try
        {
            Outer(rethrowSameObject);
        }
        catch (Exception ex)
        {
            return ex;
        }
        return new UnreachableException();
    }

    static void Outer(bool rethrowSameObject)
    {
        try
        {
            Fail();
        }
        catch (Exception ex)
        {
            if (rethrowSameObject)
            {
                throw;
            }
            throw ex;                    // попередження CA2200: стек скидається
        }
    }

    static void Fail() => throw new InvalidOperationException("помилка");

    public static string Frames(Exception ex)
    {
        StackFrame[] frames = new StackTrace(ex).GetFrames();
        string result = frames[0].GetMethod()!.Name;
        for (int i = 1; i < frames.Length; i++)
        {
            result += " <- " + frames[i].GetMethod()!.Name;
        }
        return result;
    }
}
