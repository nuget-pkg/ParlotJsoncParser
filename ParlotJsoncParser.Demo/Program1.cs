namespace Global.Demo;
using System;
using System.Collections.Generic;
using static Core.CoreObject;

class Program1
{
    static void Main()
    {
        string jsoncText = """
                           "https:\/\/jp.pornhub.com\/view_video.php?viewkey=6b253443761f0"
                           """;
        //string jsoncText = """
        //                   "https://jp.pornhub.com/view_video.php?viewkey=6b253443761f0"
        //                   """;
        try
        {
            var result = ParlotJsoncParser.ParseJson(jsoncText);
            Echo(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"エラー: {ex.Message}");
        }
    }
}
