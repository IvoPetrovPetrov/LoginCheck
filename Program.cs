namespace LoginCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string correctUsername = "test";
            string correctPassword = "0000";

            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            if (username == correctUsername)
            {
                Console.Write("Enter password: ");
                string password = Console.ReadLine();

                if (password == correctPassword)
                {
                    Console.WriteLine("Login successful! Correct username and password!");
                }
                else
                {
                    Console.WriteLine("Correct username but wrong password!");
                }
            }
            else
            {
                Console.WriteLine("Wrong username!");
            }
        }
    }
}