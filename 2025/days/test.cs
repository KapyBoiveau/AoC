
namespace _2025.Days
{
    public partial class Test
    {
        public static void Run()
        {
            List<string> tags = ["hello:world", "cle:valeur:nonsense"];

            string hello = tags.Select(tag => tag.Split(':'))
                .First(tag => tag[0] == "hello")[1];

            string cle = tags.Select(tag => tag.Split(':', 2))
                .First(tag => tag[0] == "cle")[1];

            Console.WriteLine($"cle : {cle}");
        }
    }
}