using Global;
using Microsoft.Testing.Platform.Extensions.Messages;
using System.Runtime.CompilerServices;
using static Core.CoreObject;

[TestClass]
public sealed class Test4
{
    static Test4()
    {
        Core.CoreObject.JsonParser = new ParlotJsonHandler();
    }
    private static string GeminiSuperFullName(object obj, [CallerMemberName] string methodName = "")
    {
        // 引数を省略しても、コンパイラが自動的に呼び出し元のメソッド名を入れます
        return $"#⁅✨{methodName}()✨⁆(CLASS:🌐⁅{obj.GetType().FullName}⁆🌐)";
    }
    [TestMethod]
    public void TestMethod1()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson("""
            {
              "a": 1,
              "b": [0b10, 22, 222],
              "c": 3
            }
            """);
        Echo(eo, "▶eo");
        var clone = eo.Clone();
        clone.Trim(maxCount: 2);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "{\"a\":1,\"b\":[2,22],\"c\":3}");
        clone = eo.Clone();
        clone.Trim(maxDepth: 1);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "{\"a\":1,\"b\":[],\"c\":3}");
    }
    [TestMethod]
    public void TestMethod2()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson("""
            {
              "a": [],
              "b": [0b10, 22, 222],
              "c": { "d": 3 }
            }
            """);
        Echo(eo, "▶eo");
        var clone = eo.Clone();
        clone.Trim(maxCount: 2);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "{\"a\":[],\"b\":[2,22],\"c\":{\"d\":3}}");
        clone = eo.Clone();
        clone.Trim(maxDepth: 1);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "{\"a\":[],\"b\":[],\"c\":{}}");
    }
    [TestMethod]
    public void TestMethod3()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson("""
            [
              {
                "a": [],
                "b": [0b10, 22, 222],
                "c": { "d": 3 }
              },
              100,
              200
            ]
            """);
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "[{\"a\":[],\"b\":[2,22,222],\"c\":{\"d\":3}},100,200]");
        var clone = eo.Clone();
        clone.Trim(maxDepth: 2, maxCount: 2);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "[{\"a\":[],\"b\":[],\"c\":{}},100]");
        clone = eo.Clone();
        clone.Trim(maxDepth: 3, maxCount: 2);
        Echo(clone, "▶clone");
        Assert.AreEqual(actual: ObjectToJson(clone), expected: "[{\"a\":[],\"b\":[2,22],\"c\":{\"d\":3}},100]");
    }
}
