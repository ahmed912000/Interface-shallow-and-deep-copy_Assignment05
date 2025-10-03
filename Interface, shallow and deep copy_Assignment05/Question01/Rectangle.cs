namespace Interface__shallow_and_deep_copy_Assignment05.Question01;

internal class Rectangle: IRectangle
{
    public int Area { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
        Area = width * height;
    }
    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle: Width = {Width}, Height = {Height}, Area = {Area}");
    }

}
