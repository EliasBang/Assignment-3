using Spectre.Console;
namespace Assignment_3;

class Program
{
    static void Main()
    {
        bool loop = true;

        AnsiConsole.MarkupLine($"[blue]Welcome to Elias' calculator[/].");

        while (loop)
        {
            AnsiConsole.MarkupLine($"[blue]Use[/]:\n[red]+[/] for addition.\n[red]-[/] for subtraction.\n[red]*[/] for multiplication.\n[red]/[/] for division.\n[yellow]Space between number and operator is required. Max 2 values[/]");
            AnsiConsole.MarkupLine($"[green]Your input here:[/]");

            string[] questionArray = Console.ReadLine().Split(" ");
            List<float> values = [];
            for (int i = 0; i < questionArray.Length; i++)
            {
                if (float.TryParse(questionArray[i], out float output))
                    values.Add(output);

                else if (i == 0 || i == 2)
                {
                    AnsiConsole.MarkupLine($"[red]Error: Input not accepted[/]\nTry again.");
                    return;
                }
            }

            Calculator result = new() { Value1 = values[0], Value2 = questionArray[1], Value3 = values[1] };

            AnsiConsole.MarkupLine($"[blue]The answer is:[/] {result.Result}");

            var restartPrompt = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("\n[blue]Restart?[/]")
                    .AddChoices("Yes", "No"));

            switch (restartPrompt)
            {
                case "Yes":
                    break;
                case "No":
                    loop = false;
                    break;
            }

        }
    }
}

class Calculator
{
    private float value1;
    public float Value1
    {
        get
        {
            return value1;
        }
        set
        {
            value1 = value;
        }
    }

    private string value2;
    public string Value2
    {
        get
        {
            return value2;
        }
        set
        {
            value2 = value;
        }
    }

    private float value3;
    public float Value3
    {
        get
        {
            return value3;
        }
        set
        {
            value3 = value;
        }
    }

    private float result;
    public float Result
    {
        get
        {
            result = Calculate(value1, value2, value3);
            return result;
        }
        set
        {

        }
    }


    float Calculate(float value1, string value2, float value3)
    {
        return value2 switch
        {
            "+" => value1 + value3,
            "-" => value1 - value3,
            "*" => value1 * value3,
            "/" => value1 / value3,
            _ => throw new Exception()
        };
    }

    // Greide ikke finne ut av hvordan jeg skulle bruke overload i koden min, men jeg la de her bare for å vise at jeg forstår mer eller mindre hvordan det virker.
    float Calculate(int value1, string value2, float value3)
    {
        return value2 switch
        {
            "+" => value1 + value3,
            "-" => value1 - value3,
            "*" => value1 * value3,
            "/" => value1 / value3,
            _ => throw new Exception()
        };
    }

    float Calculate(float value1, string value2, int value3)
    {
        return value2 switch
        {
            "+" => value1 + value3,
            "-" => value1 - value3,
            "*" => value1 * value3,
            "/" => value1 / value3,
            _ => throw new Exception()
        };
    }

    int Calculate(int value1, string value2, int value3)
    {
        return value2 switch
        {
            "+" => value1 + value3,
            "-" => value1 - value3,
            "*" => value1 * value3,
            "/" => value1 / value3,
            _ => throw new Exception()
        };
    }

}