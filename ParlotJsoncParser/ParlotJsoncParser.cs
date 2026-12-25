namespace Global;

using Parlot;
using Parlot.Fluent;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static Parlot.Fluent.Parsers;

public static class ParlotJsoncParser
{
    private static readonly Parser<object?> Jsonc;
    private static readonly Parser<IReadOnlyList<object?>> JsoncList;
    private static readonly Parser<TextSpan> CommentAndWhiteSpace;

    static ParlotJsoncParser()
    {
        // 空白・改行・単一行コメント(//)・複数行コメント(/* */)をまとめてスキップするパーサ
        CommentAndWhiteSpace = Capture(
            ZeroOrMany(
                OneOf(
                    Literals.WhiteSpace(includeNewLines: true),
                    Literals.Comments("//"),
                    Literals.Comments("/*", "*/")
                )
            )
        );

        // 1. 文字列（ダブルクオート・シングルクオート両対応）
        var jsonString = OneOf(
            Terms.String(StringLiteralQuotes.Double, escapes: StringEscapes.JavaScript),
            Terms.String(StringLiteralQuotes.Single, escapes: StringEscapes.JavaScript)
        ).Then(span => span.ToString());

        // 2. 16進数・2進数リテラル（符号 - / + 対応）
        var numberSign = ZeroOrOne(Terms.Char('-').Or(Terms.Char('+')));

        // 符号の直前に空白・改行・コメントが来る前提なら、先頭でスキップしてから読む
        var hexNumber = CommentAndWhiteSpace
            .SkipAnd(numberSign)
            .AndSkip(Literals.Text("0x", caseInsensitive: true))
            .And(Literals.Pattern(c => Character.IsHexDigit(c)))
            .Then<object?>(x =>
            {
                var (signs, hexSpan) = x;
                decimal val = HexToDecimalInteger(hexSpan.ToString());
                if (signs.Count > 0 && signs[0] == '-')
                {
                    val = -val;
                }
                return val;
            });

        var binNumber = CommentAndWhiteSpace
            .SkipAnd(numberSign)
            .AndSkip(Literals.Text("0b", caseInsensitive: true))
            .And(Literals.Pattern(c => c == '0' || c == '1'))
            .Then<object?>(x =>
            {
                var (signs, binSpan) = x;
                decimal val = BinToDecimalInteger(binSpan.ToString());
                if (signs.Count > 0 && signs[0] == '-')
                {
                    val = -val;
                }
                return val;
            });
        // 3. 10進数（decimal）およびリテラル値
        var decimalNumber = Terms.Decimal().Then<object?>(x => x);
        var jsonNumber = OneOf(binNumber, hexNumber, decimalNumber);

        var jsonTrue = Terms.Text("true").Then<object?>(_ => true);
        var jsonFalse = Terms.Text("false").Then<object?>(_ => false);
        var jsonNull = Terms.Text("null").Then<object?>(_ => null);

        // 再帰的な定義
        var jsonValue = Deferred<object?>();

        var comma = Terms.Char(',');

        // 4. 配列（空配列 [] および末尾カンマ許容、常に List<object?> を返す）
        var jsonArray = Terms.Char('[')
            .SkipAnd(
                ZeroOrOne(
                    Separated(comma, jsonValue).AndSkip(ZeroOrOne(comma))
                )
            )
            .AndSkip(Terms.Char(']'))
            .Then<object?>(x => x.Count > 0 ? new List<object?>(x[0]) : new List<object?>());

        // 5. オブジェクトのキー（クオートあり文字列、またはクオートなし識別子）
        var jsonKey = OneOf(
            jsonString,
            Terms.Identifier().Then(span => span.ToString())
        );

        // 6. オブジェクトのプロパティと本体（空オブジェクト {} および末尾カンマ許容）
        var jsonProperty = jsonKey
            .AndSkip(Terms.Char(':'))
            .And(jsonValue)
            .Then(x => new KeyValuePair<string, object?>(x.Item1, x.Item2));

        var jsonObject = Terms.Char('{')
            .SkipAnd(
                ZeroOrOne(
                    Separated(comma, jsonProperty).AndSkip(ZeroOrOne(comma))
                )
            )
            .AndSkip(Terms.Char('}'))
            .Then<object?>(groups =>
            {
                var dict = new Dictionary<string, object?>();
                if (groups.Count > 0)
                {
                    foreach (var prop in groups[0])
                    {
                        dict[prop.Key] = prop.Value;
                    }
                }
                return dict;
            });

        // 再帰のバインド
        jsonValue.Parser = OneOf(jsonString, jsonNumber, jsonObject, jsonArray, jsonTrue, jsonFalse, jsonNull);

        // 7. エントリポイント
        Jsonc = jsonValue
            .AndSkip(CommentAndWhiteSpace)
            .Eof();

        // 「JSON値 + 任意のカンマ（0個または1個）」の繰り返しとすることで、
        // 空白・コメント区切り、カンマ区切り、末尾カンマ、それらの混在をすべて許容する
        JsoncList = ZeroOrMany(jsonValue.AndSkip(ZeroOrOne(comma)))
            .AndSkip(CommentAndWhiteSpace)
            .Eof();
    }

    public static object? ParseJson(string input)
    {
        var context = new ParseContext(new Scanner(input))
        {
            WhiteSpaceParser = CommentAndWhiteSpace
        };

        if (Jsonc.TryParse(context, out var result))
        {
            return result;
        }
        throw new ParseException($"Failed to parse JSONC value (at: {context.Scanner.Cursor.Position})");
    }

    public static object?[] ParseJsonSequence(string input)
    {
        var context = new ParseContext(new Scanner(input))
        {
            WhiteSpaceParser = CommentAndWhiteSpace
        };

        if (JsoncList.TryParse(context, out var result) && result is not null)
        {
            return result.ToArray();
        }
        throw new ParseException($"Failed to parse JSONC list (at: {context.Scanner.Cursor.Position})");
    }

    static string DecimalIntegerToHex(decimal value)
    {
        Span<int> bits = decimal.GetBits(value);
        uint hi = (uint)bits[2];
        uint mid = (uint)bits[1];
        uint lo = (uint)bits[0];
        return $"{hi:x8}{mid:x8}{lo:x8}";
    }

    static decimal HexToDecimalInteger(string hex)
    {
        decimal result = 0;
        foreach (var c in hex)
        {
            if (!Uri.IsHexDigit(c))
            {
                throw new FormatException($"Invalid hex digit: {c}");
            }
            result *= 16;
            result += Uri.FromHex(c);
        }
        return result;
    }

    static decimal BinToDecimalInteger(string bin)
    {
        decimal result = 0;
        foreach (var c in bin)
        {
            if (c != '0' && c != '1')
            {
                throw new FormatException($"Invalid binary digit: {c}");
            }
            result *= 2;
            result += c - '0';
        }
        return result;
    }
}