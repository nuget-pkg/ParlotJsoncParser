namespace Global.Demo;
using System;
using System.Collections.Generic;

class Program1
{
    static void Main()
    {
        string jsoncText = @"
          [
            0b11,""xyz""
          ]";
        try
        {
            var result = ParlotJsoncParser.ParseJson(jsoncText);

            if (result is Dictionary<string, object?> dict)
            {
                if (dict.ContainsKey("name")) Console.WriteLine($"  Name: {dict["name"]}");
            }
            else if (result is List<object?> list)
            {
                Console.WriteLine($"  要素: {string.Join(", ", list)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"エラー: {ex.Message}");
        }
    }
}
