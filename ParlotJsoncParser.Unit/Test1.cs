using System.Runtime.CompilerServices;
using static Global.EasyObject;
[TestClass]
public sealed class Test1
{
    private static string GeminiSuperFullName(object obj, [CallerMemberName] string methodName = "")
    {
        // 引数を省略しても、コンパイラが自動的に呼び出し元のメソッド名を入れます
        return $"#⁅✨{methodName}()✨⁆(CLASS:🌐⁅{obj.GetType().FullName}⁆🌐)";
    }
    [TestMethod]
    public void TestMethod1()
    {
        //ForceAscii = true;
        //EasyObject eo = "helloワールド";
        //Echo(eo.ToJson(), "▶eo.ToJson()");
        // "hello\u30EF\u30FC\u30EB\u30C9"
        var result = Global.ParlotJsoncParser.ParseJsonSequence(@"""hello\u30EF\u30FC\u30EB\u30C9""");
        Echo(result, "▶result");
        Assert.AreEqual(expected: "helloワールド", actual: result[0]);
        AssertIdentical(expected: FromJson(@"[""helloワールド""]"), actual: result);
        AssertIdentical(expected: NewArray("helloワールド"), actual: result);
        result = Global.ParlotJsoncParser.ParseJsonSequence(@"1,2 , 3");
        AssertIdentical(expected: NewArray(1, 2, 3), actual: result);
        var value = Global.ParlotJsoncParser.ParseJson(@"123");
        Assert.AreEqual(expected: 123m, actual: value);
        value = Global.ParlotJsoncParser.ParseJson(@"null");
        Assert.IsNull(value);
        value = Global.ParlotJsoncParser.ParseJson(@"[1,2 , 3]");
        Echo(value, "▶value");
        Assert.AreEqual(expected: "[1,2,3]", actual: ObjectToJson(value));
        Pass(GeminiSuperFullName(this));
        AssertIdentical(expected: new object[] { 11, 22, 33 }, actual: NewArray(11, 22, 33));
        Pass(GeminiSuperFullName(this));
        var data1 = new Dictionary<string, object?> {
        { "Apple", 1 },
        { "Banana", 2 },
        { "List", NewArray(11, 22, 33) },
    };
        var data2 = new { Apple = 1, Banana = 2, List = NewArray(11, 22, 33) };
        Echo(data1, "▶data1");
        Echo(data2, "▶data2");
        AssertIdentical(expected: data1, actual: data2);
        Pass(GeminiSuperFullName(this));
    }
}
