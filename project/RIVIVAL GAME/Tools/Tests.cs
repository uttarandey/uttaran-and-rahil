using System;
using Rival.Tests;
class Tests
{
    static int Main()
    {
        int ok=0,failed=0;
        foreach (var suite in typeof(Tests).Assembly.GetTypes())
        foreach (var method in suite.GetMethods())
        {
            if (!Attribute.IsDefined(method,typeof(TestAttribute))) continue;
            try { method.Invoke(Activator.CreateInstance(suite),null); Console.WriteLine("PASS "+method.Name); ok++; }
            catch (Exception ex) { Console.WriteLine("FAIL "+method.Name+" "+ex.GetBaseException()); failed++; }
        }
        Console.WriteLine(ok+" passed, "+failed+" failed"); return failed==0?0:1;
    }
}
