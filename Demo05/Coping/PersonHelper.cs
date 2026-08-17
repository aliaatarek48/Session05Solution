using System.Text.Json;

namespace Demo05.Coping
{
    // Static Helper Class: Provides utility methods for Person
    // and does not need to be instantiated.
    internal static class PersonHelper
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            IncludeFields = true
        };

        public static Person DeepCopy(Person source)
        {

            // Serializing then deserializing rebuilds the entire object graph from scratch -
            // the new Person, its Address

            string json = JsonSerializer.Serialize(source, options);
            return JsonSerializer.Deserialize<Person>(json, options)!;
        }
    }
}
