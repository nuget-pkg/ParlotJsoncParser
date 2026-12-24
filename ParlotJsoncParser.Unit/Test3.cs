using Global;
using Microsoft.Testing.Platform.Extensions.Messages;
using System.Runtime.CompilerServices;
using static Core.CoreObject;

[TestClass]
public sealed class Test3
{
    static Test3()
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
        Echo(decimal.MaxValue, "▶decimal.MaxValue");
        //✅❝𝑪𝒉𝒆𝒄𝒌：▶decimal.MaxValue❞✅: 79228162514264337593543950335
        Echo(decimal.MinValue, "▶decimal.MinValue");
        //✅❝𝑪𝒉𝒆𝒄𝒌：▶decimal.MinValue❞✅: -79228162514264337593543950335
        Core.CoreObject eo = FromJson("0xffffffff");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "4294967295");
        eo = FromJson("0XFFFFFFFFFF");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "1099511627775");
        eo = FromJson("0xFFFFFFFFFFFFFFFFFFFFFFFF");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "79228162514264337593543950335");
        eo = FromJson("-0XFFFFFFFFFF");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-1099511627775");
        eo = FromJson("-0xFFFFFFFFFFFFFFFFFFFFFFFF");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-79228162514264337593543950335");
        eo = FromJson("79228162514264337593543950335");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "79228162514264337593543950335");
        eo = FromJson("-79228162514264337593543950335");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-79228162514264337593543950335");
    }
    [TestMethod]
    public void TestMethod2()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson("0b101");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "5");
        eo = FromJson("-0B101");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-5");
        string json = "";
        for (int i = 0; i < 24; i++)
        {
            json += "1111";
        }
        json = "0b" + json;
        eo = FromJson(json);
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "79228162514264337593543950335");
        json = "-" + json;
        eo = FromJson(json);
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-79228162514264337593543950335");
    }
    [TestMethod]
    public void TestMethod3()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson("0b111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "79228162514264337593543950335");
        eo = FromJson("-0b111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "-79228162514264337593543950335");
    }
    [TestMethod]
    public void TestMethod4()
    {
        Echo(GeminiSuperFullName(this), "▶GeminiSuperFullName()");
        Core.CoreObject eo = FromJson(@"
            [
              79228162514264337593543950335,
              -79228162514264337593543950335,
              0xFFFFFFFFFFFFFFFFFFFFFFFF,
              -0xFFFFFFFFFFFFFFFFFFFFFFFF,
              0b111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111,
              -0b111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111,
            ]
            ");
        Echo(eo, "▶eo");
        Assert.AreEqual(actual: ObjectToJson(eo), expected: "[79228162514264337593543950335,-79228162514264337593543950335,79228162514264337593543950335,-79228162514264337593543950335,79228162514264337593543950335,-79228162514264337593543950335]");
    }
}
