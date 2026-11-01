
using System.Text.RegularExpressions;
using Bodde.Common.Extensions;

StringExamples();
ToCsvExamples();
FromCsvExamples();
ArrayExamples();
TypeExamples();
RegexExamples();
FormatExamples();
Base64Examples();


static void StringExamples()
{
    Console.WriteLine();
    Console.WriteLine("String Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    Console.WriteLine($"((string?)null).IsNullOrEmpty() // {((string?)null).IsNullOrEmpty()}"); // true

    var value = " \t ";
    Console.WriteLine($"{value.Display()}.IsNullOrWhiteSpace() // {value.IsNullOrWhiteSpace()}"); // true

    value = "";
    Console.WriteLine($"{value.Display()}.IsEmpty // {value.IsEmpty()}"); // true

    Console.WriteLine($"((string?)null).OrEmpty() // {((string?)null).OrEmpty().Display()}"); // ""

    value = "Hello";
    Console.WriteLine($"{value.Display()}.IsNotNullOrEmpty() // {value.IsNotNullOrEmpty()}"); // true

    value = "Hello";
    Console.WriteLine($"{value.Display()}.IsNotNullOrWhiteSpace() // {value.IsNotNullOrWhiteSpace()}"); // true

    value = "Hello";
    Console.WriteLine($"{value.Display()}.IsCapitalized() // {value.IsCapitalized()}"); // true

    value = "hello";
    Console.WriteLine($"{value.Display()}.Capitalize() // {value.Capitalize()}"); // "Hello"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.Uncapitalize() // {value.Uncapitalize()}"); // "hello"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.EncloseIn(\"*\") // {value.EncloseIn("*")}"); // "*Hello*"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.EncloseIn(\"<\", \">\") // {value.EncloseIn("<", ">")}"); // "<Hello>"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.DoubleQuote() // {value.DoubleQuote()}"); // "\"Hello\""

    value = "Hello";
    Console.WriteLine($"{value.Display()}.SingleQuote() // {value.SingleQuote()}"); // "'Hello'"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.Parenthesize() // {value.Parenthesize()}"); // "(Hello)"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.SquareBracketize() // {value.SquareBracketize()}"); // "[Hello]"

    value = "Hello";
    Console.WriteLine($"{value.Display()}.CurlyBracketize() // {value.CurlyBracketize()}"); // "{Hello}"

    value = "box";
    Console.WriteLine($"{value.Display()}.Pluralize() // {value.Pluralize()}"); // "boxes"

    value = "HelloWorld";
    Console.WriteLine($"{value.Display()}.Hyphenize() // {value.Hyphenize()}"); // "hello-world"

    value = "hello-world";
    Console.WriteLine($"{value.Display()}.Dehyphenize() // {value.Dehyphenize()}"); // "helloWorld"

    value = "A,B,C";
    Console.WriteLine($"{value.Display()}.Tokenize(',') // {value.Tokenize(',').Display()}"); // ["A", "B", "C"]

    value = "A, B, C";
    Console.WriteLine($"{value.Display()}.Tokenize(',') // {value.Tokenize(',').Display()}"); // ["A", " B", " C"]

    value = "A, B, C";
    Console.WriteLine($"{value.Display()}.Tokenize(',', trim: true) // {value.Tokenize(',', trim: true).Display()}"); // ["A", "B", "C"]

    value = "A|B|C";
    Console.WriteLine($"{value.Display()}.Tokenize('|') // {value.Tokenize('|').Display()}"); // ["A", "B", "C"]

    value = "A||C";
    Console.WriteLine($"{value.Display()}.Tokenize('|') // {value.Tokenize('|').Display()}"); // ["A", "", "C"]

    value = "A||C";
    Console.WriteLine($"{value.Display()}.Tokenize('|', removeEmpty: true) // {value.Tokenize('|', removeEmpty: true).Display()}"); // ["A", "C"]

    value = "A| |C";
    Console.WriteLine($"{value.Display()}.Tokenize('|', removeEmpty: true) // {value.Tokenize('|', removeEmpty: true).Display()}"); // ["A", " ", "C"]

    value = "A| |C";
    Console.WriteLine($"{value.Display()}.Tokenize('|', trim: true, removeEmpty: true) // {value.Tokenize('|', trim: true, removeEmpty: true).Display()}"); // ["A", "C"]

    value = "A<->B<->C";
    Console.WriteLine($"{value.Display()}.Tokenize(separator: \"<->\") // {value.Tokenize("<->").Display()}");

    value = "10";
    Console.WriteLine($"{value.Display()}.ConvertTo<int>() // {value.ConvertTo<int>().Display()}");

    value = "10";
    Console.WriteLine($"{value.Display()}.ConvertTo(typeof(int)) // {value.ConvertTo(typeof(int)).Display()}");

    value = "3.14";
    Console.WriteLine($"{value.Display()}.ConvertTo<decimal>() // {value.ConvertTo<decimal>().Display()}");

    value = "2:15:30";
    Console.WriteLine($"{value.Display()}.ConvertTo<TimeSpan>() // {value.ConvertTo<TimeSpan>().Display()}");

    value = "2009-06-15T13:45:30Z";
    Console.WriteLine($"{value.Display()}.ConvertTo<DateTime>() // {value.ConvertTo<DateTime>().Display()}");

    value = "2009-06-15T13:45:30Z";
    Console.WriteLine($"{value.Display()}.ConvertTo(typeof(DateTimeOffset)) // {value.ConvertTo(typeof(DateTimeOffset)).Display()}");

    
}

static void ToCsvExamples()
{
    Console.WriteLine();
    Console.WriteLine("ToCsv Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    string[] values = ["A", "B", "C"];

    Console.WriteLine($"{values.Display()}.ToCsv() // {values.ToCsv().Display()}"); // "A,B,C"

    Console.WriteLine($"{values.Display()}.ToCsv(separator: \"; \") // \"{values.ToCsv(separator: "; ")}\""); //  "A; B; C"

    var employees = new[]
    {
        new { Name = "John", Surname = "Smith", Age = 35 },
        new { Name = "Mario", Surname = "Rossi", Age = 23 }
    };

    var csv3 = employees.ToCsv(
        formatter: e => $"{e.Surname}, {e.Name} ({e.Age})",
        separator: "; "
    );
    Console.WriteLine($"<employees>.ToCsv(formatter: e => $\"{{e.Surname}}, {{e.Name}} {{e.Age}})\", separator: \"; \") // {csv3.Display()}"); // "Smith, John (35); Rossi, Mario (23)"
}

static void FromCsvExamples()
{
    Console.WriteLine();
    Console.WriteLine("FromCsv Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    string input1 = "A, B, C";
    Console.WriteLine($"{input1.Display()}.FromCsv() // {input1.FromCsv().Display()}"); // ["A", "B", "C"]

    string input2 = "A, B, C";
    Console.WriteLine($"{input2.Display()}.FromCsv(trim: false): {input2.FromCsv(trim: false).Display()}"); // ["A", " B", " C"]

    string input3 = "A, B, , C";
    Console.WriteLine($"{input3.Display()}.FromCsv() // {input3.FromCsv().Display()}"); // ["A", " B", " ", "C"]

    string input4 = "A, B, , C";
    Console.WriteLine($"{input4.Display()}.FromCsv(removeEmpty: true) // {input4.FromCsv(removeEmpty: true).Display()}"); // ["A", "B", "C"]

    string input5 = "10, 20, 30";
    Console.WriteLine($"{input5.Display()}.FromCsv<int>() // {input5.FromCsv<int>().Display()}"); // [10, 20, 30]

    string input6 = "true, false, true";
    Console.WriteLine($"{input6.Display()}.FromCsv<bool>() // {input6.FromCsv<bool>().Display()}"); // [true, false, true]

    string input7 = "A|B|C";
    Console.WriteLine($"{input7.Display()}.FromCsv(separator: \"|\") // {input7.FromCsv(separator: "|").Display()}"); // ["A", "B", "C"]
}

static void ArrayExamples()
{
    Console.WriteLine();
    Console.WriteLine("Array Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    string[]? nullValues = null;
    string[] emptyValues = [];
    int[] values = [1, 2, 3];

    Console.WriteLine($"((string[])null).IsNullOrEmpty() // {nullValues.IsNullOrEmpty()}"); // true
    Console.WriteLine($"{emptyValues.Display()}.IsNullOrEmpty() // {emptyValues.IsNullOrEmpty()}"); // true
    Console.WriteLine($"{values.Display()}.IsNullOrEmpty() // {values.IsNullOrEmpty()}"); // false

    Console.WriteLine($"((string[])null).IsNullOrEmpty() // {nullValues.IsNotNullOrEmpty()}"); // false
    Console.WriteLine($"{emptyValues.Display()}.IsNotNullOrEmpty() // {emptyValues.IsNotNullOrEmpty()}"); // false 
    Console.WriteLine($"{values.Display()}.IsNotNullOrEmpty() // {values.IsNotNullOrEmpty()}"); // true

    Console.WriteLine($"{emptyValues.Display()}.IsEmpty() // {emptyValues.IsEmpty()}"); // true

    Console.WriteLine($"{values.Display()}.IsEmpty() // {values.IsEmpty()}"); // false

    Console.WriteLine($"((string[])null).OrEmpty() // {nullValues.OrEmpty().Display()}"); // []

    Console.WriteLine($"{values.Display()}.OrEmpty() // {values.OrEmpty().Display()}"); // [1, 2, 3]
}

static void TypeExamples()
{
    Console.WriteLine();
    Console.WriteLine("Type Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    Console.WriteLine($"typeof(Employee).IsCollection() // {typeof(Employee).IsCollection().Display()}"); // false
    Console.WriteLine($"typeof(string).IsCollection() // {typeof(string).IsCollection().Display()}"); // false
    Console.WriteLine($"typeof(int[]).IsCollection() // {typeof(int[]).IsCollection().Display()}"); // true

    Console.WriteLine($"typeof(Employee).GetPropertyNames() // {typeof(Employee).GetPropertyNames().Display()}");

    Console.WriteLine($"typeof(Employee).GetPropertyInfos() // {typeof(Employee).GetPropertyInfos().Display()}");
}

static void RegexExamples()
{
    Console.WriteLine();
    Console.WriteLine("Regex Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    var index = 1;

    RegexGetMatchValuesExample(
        regexName: $"regex{index++}",
        pattern: @"[Cc]all me (\w+)", 
        text: "Call me Sarah, don't call me Sally!"
        );

    Console.WriteLine();
    
    RegexGetGroupValuesExample(
        regexName: $"regex{index++}",
        pattern: @"(\w+)-(\w+)", 
        text: "one-two three-four"
        );
    
    Console.WriteLine();

    MatchCollectionGetGroupValuesExample(
        regexName: $"regex{index++}",
        pattern: @"(\w+)", 
        text: "Call me Sally."
        );
    
    Console.WriteLine();

    RegexGetNamedGroupValuesExample(
        regexName: $"regex{index++}",
        pattern: @"(?<name>Sally)", 
        text: "Call me Sally.", 
        groupName: "name"
        );
    
    Console.WriteLine();

    RegexGetNamedGroupValuesExample(
        regexName: $"regex{index++}",
        pattern: @"[Cc]all me (?<name>\w+)", 
        text: "Call me Sarah, don't call me Sally!", 
        groupName: "name"
        );

            
    Console.WriteLine();

    MatchCollectionGetNamedGroupsValuesExample(
        regexName: $"regex{index++}",
        pattern: @"(?<verb>\w+)\s+(?<pronoun>\w+)\s(?<name>\w+)\.", 
        text: "Call me Sally.", 
        groupNames: ["verb", "pronoun", "name"]
        );
}


static void RegexGetMatchValuesExample(
    string regexName,
    string pattern, 
    string text)
{
    var regex = new Regex(pattern);

    var regexStatement = $"var {regexName} = new Regex(@{pattern.Display()});";
    Console.WriteLine(regexStatement);

    var command = $"{regexName}.GetMatchValues({text.Display()});";
    var result = regex.GetMatchValues(text);
    Console.WriteLine($"{command} // {result.Display()}");
}

static void RegexGetGroupValuesExample(
    string regexName,
    string pattern, 
    string text)
{
    var regex = new Regex(pattern);

    var regexStatement = $"var {regexName} = new Regex(@{pattern.Display()});";
    Console.WriteLine(regexStatement);

    var command = $"{regexName}.GetGroupValues({text.Display()});";
    var result = regex.GetGroupValues(text);
    Console.WriteLine($"{command} // {result.Display()}");
}

static void RegexGetNamedGroupValuesExample(
    string regexName,
    string pattern, 
    string text, 
    string groupName)
{
    var regex = new Regex(pattern);

    var regexStatement = $"var {regexName} = new Regex(@{pattern.Display()});";
    Console.WriteLine(regexStatement);

    var command = $"{regexName}.GetGroupValues({text.Display()}, {groupName.Display()});";
    var result = regex.GetGroupValues(text, groupName);
    Console.WriteLine($"{command} // {result.Display()}");
}


static void MatchCollectionGetGroupValuesExample(
    string regexName,
    string pattern, 
    string text)
{
    var regexStatement = $"var {regexName} = new Regex(@{pattern.Display()});";
    var matchCollectionStatement = $"var matches = {regexName}.Matches({text.Display()})";

    Console.WriteLine(regexStatement);
    Console.WriteLine(matchCollectionStatement);

    var regex = new Regex(pattern);
    var matches = regex.Matches(text);

    var command = $"matches.GetGroupValues();";
    var result = matches.GetGroupValues();
    Console.WriteLine($"{command} // {result.Display()}");

}

static void MatchCollectionGetNamedGroupsValuesExample(
    string regexName,
    string pattern, 
    string text, 
    string[] groupNames)
{
    var regexStatement = $"var {regexName} = new Regex(@{pattern.Display()});";
    var matchCollectionStatement = $"var matches = {regexName}.Matches({text.Display()})";

    Console.WriteLine(regexStatement);
    Console.WriteLine(matchCollectionStatement);

    var regex = new Regex(pattern);
    var matches = regex.Matches(text);

    foreach(var groupName in groupNames)
    {
        var command = $"matches.GetGroupValues({groupName.Display()}).FirstOrDefault();";
        var result = matches.GetGroupValues(groupName).FirstOrDefault();
        Console.WriteLine($"{command} // {result.Display()}");
    }
}



static void FormatExamples()
{
    Console.WriteLine();
    Console.WriteLine("Format Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    var engineering = new Department(1, "Engineering");

    var john = new Employee(1, "John", "Smith", 35, engineering);
    var mario = new Employee(2, "Mario", "Rossi", 23, engineering, john);

    Employee[] employees = [john, mario];

    Console.WriteLine("\n<employees>.FormatAsTable()");
    Console.WriteLine(employees.FormatAsTable());

    Console.WriteLine("\n<employees>.FormatAsTable([new (_ => _.Name),new (_ => _.Surname), new (_ => _.Department.Name, \"Department\")])");
    Console.WriteLine(employees.FormatAsTable([new(_ => _.Name), new(_ => _.Surname), new(_ => _.Department.Name, "Department")]));
}

static void Base64Examples()
{
    Console.WriteLine();
    Console.WriteLine("Base64 Examples");
    Console.WriteLine("------------------------------------------------------------------------------");

    var value = "Hello World! 123 @#$%^&*()_+";
    var base64Value = value.ToBase64();
    Console.WriteLine($"{value.Display()}.ToBase64() // {base64Value.Display()}"); // "SGVsbG8gV29ybGQhIDEyMyBAIyQlXiYqKClfKw=="

    var decodedValue = base64Value.FromBase64();
    Console.WriteLine($"{base64Value.Display()}.FromBase64() // {decodedValue.Display()}"); // "Hello World! 123 @#$%^&*()_+"
}

internal static class DisplayExtensions
{
    internal static string Display(this string[] values)
    {
        var csvValues = values.ToCsv(_ => Display(_));
        return string.Concat("[", csvValues, "]");
    }

    internal static string Display<T>(this T[] values)
    {
        var csvValues = values.ToCsv(_ => Display(_));
        return string.Concat("[", csvValues, "]");
    }

    internal static string Display(this string? value)
    {
        return value is not null ? string.Concat("\"", value, "\"") : "<null>";
    }

    internal static string Display<T>(this T value)
    {
        return value?.ToString() ?? "<null>";
    }
}


internal record Department(int Id, string Name)
{
    public override string ToString() => $"{Id} - {Name}";
}

internal record Employee(
    int Id,
    string Name,
    string Surname,
    int Age,
    Department Department,
    Employee? Manager = null
    )
{
    public override string ToString() => $"{Id} - {Name} {Surname}";
}
