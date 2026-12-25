using System.Runtime.CompilerServices;
using static Core.CoreObject;
[TestClass]
public sealed class Test5
{
    private static string GeminiSuperFullName(object obj, [CallerMemberName] string methodName = "")
    {
        // 引数を省略しても、コンパイラが自動的に呼び出し元のメソッド名を入れます
        return $"#⁅✨{methodName}()✨⁆(CLASS:🌐⁅{obj.GetType().FullName}⁆🌐)";
    }
    [TestMethod]
    public void TestMethod1()
    {
        // Association Array Test
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        var eo = FromObject(NewArray(NewArray("a", 123), NewArray("b", 456)));
        Echo(eo, "▶eo");
        Echo(eo["b"], "▶eo['b']");
        Assert.AreEqual(actual: ObjectToJson(eo["b"]), expected: @"456");
    }
    [TestMethod]
    public void TestMethod2()
    {
        // Json List Test
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        var list = FromJsonList(@"{""a"":123},{""b"":456}");
        Echo(list, "▶list");
        Assert.AreEqual(actual: ObjectToJson(list), expected: "[{\"a\":123},{\"b\":456}]");
        list = FromJsonList(@"{""a"":123}{""b"":456}");
        Echo(list, "▶list");
        Assert.AreEqual(actual: ObjectToJson(list), expected: "[{\"a\":123},{\"b\":456}]");
    }
}
