namespace TestProject1
{
    using System.Runtime.CompilerServices;
    using static Global.EasyObject;
    [TestClass]
    public sealed class Test1
    {
        /// Author: ❝Gemini (Google Large Language Model)❞さん
        /// See: https://gemini.google.com/share/90973a6196da
        /// <summary>
        /// Generates a formatted string that includes the specified object's fully qualified type name and the calling
        /// method's name.
        /// </summary>
        /// <remarks>This method is useful for logging or diagnostic scenarios where both the caller's method name
        /// and the object's type are needed. The method uses the CallerMemberName attribute to automatically capture the
        /// name of the calling method if the parameter is not specified.</remarks>
        /// <param name="obj">The object whose type information is included in the formatted string. Cannot be null.</param>
        /// <param name="methodName">The name of the calling method. This parameter is automatically supplied by the compiler and should not be set
        /// explicitly in most cases.</param>
        /// <returns>A string containing the calling method's name and the fully qualified type name of the specified object.</returns>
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
            //var result = Global.MyParlotJsoncParser.Parse(@"[""hello\u30EF\u30FC\u30EB\u30C9""]");
            var result = Global.MyParlotJsoncParser.ParseSequence(@"""hello\u30EF\u30FC\u30EB\u30C9""");
            Echo(result, "▶result");
            Assert.AreEqual(expected: "helloワールド", actual: result[0]);
            AssertIdentical(expected: FromJson(@"[""helloワールド""]"), actual: result);
            AssertIdentical(expected: NewArray("helloワールド"), actual: result);
            result = Global.MyParlotJsoncParser.ParseSequence(@"1,2,3");
            AssertIdentical(expected: NewArray(1, 2, 3), actual: result);
            var value = Global.MyParlotJsoncParser.ParseValue(@"123");
            Assert.AreEqual(expected: 123m, actual: value);
            value = Global.MyParlotJsoncParser.ParseValue(@"null");
            Assert.IsNull(value);
            // TestContextから現在のメソッド名を取得
            //var methodName = TestContext.CurrentContext.Test.MethodName;
            //AssertIdentical(expected: 333, actual: ParlotJsoncParser.Add2(111, 222));
            //Echo($"▶passed -01", title: GeminiSuperFullName(this));
            Pass(GeminiSuperFullName(this));
            AssertIdentical(expected: new object[] { 11, 22, 33 }, actual: NewArray(11, 22, 33));
            //Echo($"▶passed-02", title: GeminiSuperFullName(this));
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
            //Echo($"▶passed-03", title: GeminiSuperFullName(this));
            Pass(GeminiSuperFullName(this));
        }
    }
}
