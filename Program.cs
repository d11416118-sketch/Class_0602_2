namespace _2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Student s1 = new Student();
            Console.WriteLine(s1.GetName());

            Person p1 = new Student();
            Console.WriteLine(p1.GetName());

            IName i1 = new Student();
            Console.WriteLine(i1.GetNumber());
        }
    }
}
