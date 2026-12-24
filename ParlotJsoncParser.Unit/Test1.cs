using System.Runtime.CompilerServices;
using static Core.CoreObject;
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
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        var result = Global.ParlotJsoncParser.ParseJsonSequence(@"""hello\u30EF\u30FC\u30EB\u30C9""");
        Echo(result, "▶result");
        Assert.AreEqual(expected: "helloワールド", actual: result[0]);
        Assert.AreEqual(expected: @"[""helloワールド""]", actual: ObjectToJson(result));
        result = Global.ParlotJsoncParser.ParseJsonSequence(@"1,2 , 3");
        Assert.AreEqual(expected: @"[1,2,3]", actual: ObjectToJson(result));
        var value = Global.ParlotJsoncParser.ParseJson(@"123");
        Assert.AreEqual(expected: 123m, actual: value);
        value = Global.ParlotJsoncParser.ParseJson(@"null");
        Assert.IsNull(value);
        value = Global.ParlotJsoncParser.ParseJson(@"[1,2 , 3]");
        Echo(value, "▶value");
        Assert.AreEqual(expected: "[1,2,3]", actual: ObjectToJson(value));
        Assert.AreEqual(expected: "System.Collections.Generic.List", actual: FullName(value));
        value = Global.ParlotJsoncParser.ParseJson(@"{""a"":11, b:22}");
        Echo(value, "▶value");
        Assert.AreEqual(expected: @"{""a"":11,""b"":22}", actual: ObjectToJson(value));
        Assert.AreEqual(expected: "System.Collections.Generic.Dictionary", actual: FullName(value));
    }
}
