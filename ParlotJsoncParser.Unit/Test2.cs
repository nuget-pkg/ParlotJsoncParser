using Global;
using System.Runtime.CompilerServices;
using static Global.EasyObject;
[TestClass]
public sealed class Test2
{
    private static string GeminiSuperFullName(object obj, [CallerMemberName] string methodName = "")
    {
        // 引数を省略しても、コンパイラが自動的に呼び出し元のメソッド名を入れます
        return $"#⁅✨{methodName}()✨⁆(CLASS:🌐⁅{obj.GetType().FullName}⁆🌐)";
    }
    [TestMethod]
    public void TestMethod1()
    {
        Pass(GeminiSuperFullName(this));
        EasyObject.JsonParser = new ParlotJsonHandler();
        EasyObject eo = FromJson("0x1A");
        Echo(eo, "▶eo");
        Pass(GeminiSuperFullName(this));
    }
}
