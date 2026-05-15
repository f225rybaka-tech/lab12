using System;
interface IOperations
{
    int ToNumber();
    void ShowInfo();
}
interface IReverse
{
    string ReverseText();
}
class StringLine : ICloneable, IComparable
{
    protected string text;
    protected byte length;
    public StringLine()
    {
        text = "";
        length = 0;
    }
    public StringLine(string value)
    {
        text = value;
        length = (byte)text.Length;
    }
    public virtual void ShowInfo()
    {
        Console.WriteLine("Стрічка: " + text);
    }
    public object Clone()
    {
        return this.MemberwiseClone();
    }
    public int CompareTo(object obj)
    {
        StringLine other = obj as StringLine;

        if (other != null)
        {
            return this.text.CompareTo(other.text);
        }

        throw new Exception("Помилка порівняння");
    }
}
class DecimalString : StringLine, IOperations
{
    public DecimalString() : base("0")
    {
    }

    public DecimalString(string value)
    {
        if (IsCorrect(value))
            text = value;
        else
            text = "0";

        length = (byte)text.Length;
    }
    public DecimalString(int number)
    {
        text = number.ToString();
        length = (byte)text.Length;
    }
    private bool IsCorrect(string value)
    {
        if (string.IsNullOrEmpty(value))
            return false;

        for (int i = 0; i < value.Length; i++)
        {
            if (i == 0 && (value[i] == '+' || value[i] == '-'))
                continue;

            if (!char.IsDigit(value[i]))
                return false;
        }

        return true;
    }
    public int ToNumber()
    {
        return int.Parse(text);
    }
    public DecimalString Difference(DecimalString other)
    {
        int result = this.ToNumber() - other.ToNumber();
        return new DecimalString(result);
    }

    public bool IsGreater(DecimalString other)
    {
        return this.ToNumber() > other.ToNumber();
    }

    public bool IsLess(DecimalString other)
    {
        return this.ToNumber() < other.ToNumber();
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Десяткова стрічка: " + text);
    }

    public new object Clone()
    {
        return new DecimalString(this.text);
    }

    public new int CompareTo(object obj)
    {
        DecimalString other = obj as DecimalString;

        if (other != null)
        {
            return this.ToNumber().CompareTo(other.ToNumber());
        }

        throw new Exception("Помилка сортування");
    }
     public string ReverseText()
    {
        char[] symbol = text.ToCharArray();
        Array.Reverse(symbol);
        return new string(symbol);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            DecimalString[] arr = new DecimalString[6];

            Console.WriteLine("Введення перших трьох об'єктів:\n");

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Введіть число: ");
                string value = Console.ReadLine();

                arr[i] = new DecimalString(value);
            }
            for (int i = 0; i < 3; i++)
            {
                arr[i + 3] = (DecimalString)arr[i].Clone();
            }

            Console.WriteLine("\nМасив після клонування:\n");

            foreach (DecimalString item in arr)
            {
                item.ShowInfo();
            }
            Array.Sort(arr);
            Console.WriteLine("\nМасив після сортування:\n");
            foreach (DecimalString item in arr)
            {
                item.ShowInfo();
            }
            Console.WriteLine("\nРобота методів:\n");
            DecimalString a = new DecimalString("-4");
            DecimalString b = new DecimalString("6");
            DecimalString result = a.Difference(b);
            Console.WriteLine("Перше число:");
            a.ShowInfo();
            Console.WriteLine("Друге число:");
            b.ShowInfo();

            Console.WriteLine("Різниця:");
            result.ShowInfo();

            Console.WriteLine("Перше більше другого? " + a.IsGreater(b));
            Console.WriteLine("Перше менше другого? " + a.IsLess(b));
            Console.WriteLine("\n reverse");
            Console.WriteLine(arr[0].ReverseText());
            Console.WriteLine(arr[2].ReverseText());
            Console.WriteLine(arr[4].ReverseText());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Виникла помилка: " + ex.Message);
        }

        Console.ReadKey();
    }
}
