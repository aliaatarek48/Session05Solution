using Demo05.Coping;

namespace Demo05.ExtensionMethods
{
    internal static class PersonExtensions
    {
        public static string GetDisplayName(this Person person)
        {
            return $"{person.Name} ({person.Age})";
        }

        public static bool IsAdult(this Person person)
        {
            return person.Age >= 18;
        }
    }
}
