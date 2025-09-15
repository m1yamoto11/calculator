namespace ConsoleApp;

public class Calculator
{
    private double memory = 0;
    
    public double Add(double a, double b)
    {
        return a + b;
    }
    
    public double Subtract(double a, double b)
    {
        return a - b;
    }
    
    public double Multiply(double a, double b)
    {
        return a * b;
    }
    
    public double Divide(double a, double b)
    {
        return a / b;
    }
    
    public double Percent(double number, double percent)
    {
        return (number * percent) / 100;
    }
    
    public double Reciprocal(double number)
    {
        return 1 / number;
    }
    
    public double Square(double number)
    {
        return number * number;
    }
    
    public double SquareRoot(double number)
    {
        return Math.Sqrt(number);
    }
    
    public void MemoryAdd(double value)
    {
        memory = memory + value;
    }
    
    public void MemorySubtract(double value)
    {
        memory = memory - value;
    }
    
    public double MemoryRecall()
    {
        return memory;
    }
    
    public void MemoryClear()
    {
        memory = 0;
    }
}