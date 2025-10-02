internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter your name");
        string name=Console.ReadLine();
        Console.WriteLine("Enter your roll no");
        string roll=Console.ReadLine();
        Console.WriteLine("Enter your CLASS");
        string standrad= Console.ReadLine();
        Console.WriteLine("Enter your Hindi Marks");
        int Hindi=int.Parse(Console.ReadLine());
        Console.WriteLine("Enter your English Marks");
        int English = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter your Math Marks");
        int Math = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter your Physics Marks");
        int physics = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter your Chemistry Marks");
        int chemistry = int.Parse(Console.ReadLine());
        int obtain = Hindi + English + Math + physics + chemistry;
        int percent = obtain * 100 / 500;
        Console.WriteLine("---------------Student Marksheet-----------------");
        Console.WriteLine("your name is:{0}",name);
        Console.WriteLine("your roll is:{0}", roll);
        Console.WriteLine("your class is:{0}", standrad);
        Console.WriteLine("your obtain marks are :{0}",obtain);
        Console.WriteLine("your obtain percentage are :{0}", percent);
        if (percent >= 80)
        {
            Console.WriteLine("Grade A-1");
        }
        else if(percent >= 70)
        {
            Console.WriteLine("Grade-A");
        }
        else if (percent >= 60)
        {
            Console.WriteLine("Grade-B");
        }
        else if (percent >= 50)
        {
            Console.WriteLine("Grade-C");
        }
        else if (percent >= 40)
        {
            Console.WriteLine("Grade-D");
        }
        else if (percent >= 33)
        {
            Console.WriteLine("Grade-E");
        }
        else
        {
            Console.WriteLine("Fail");
        }


    }
}