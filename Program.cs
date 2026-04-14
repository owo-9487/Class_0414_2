namespace Class_0414_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();
            Console.WriteLine(s.GetName());

            Caller c1 = new Caller();
            c1.CallGetName(s);

            c1.CallGetName(new Student());
        }
    }
}
