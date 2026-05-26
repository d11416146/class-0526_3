namespace class0526_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p1 = new Person();
            IGroup q1 = p1;
            Console.WriteLine(q1.GetGroup());

            IData d1 = p1;
            Console.WriteLine(d1.GetData());
            IName n1= p1;
            Console.WriteLine(p1.GetName());
            Console.WriteLine(n1.GetGroup());
            Console.WriteLine(n1.GetData());

            Student s1= new Student();
            IData d2 = s1;
            Console.WriteLine(s1.GetData());
        }
    }
}
