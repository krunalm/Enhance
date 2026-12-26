namespace Enhance.Logic.Models
{
    public class Scanner
    {
        public Scanner(string id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// The WIA device ID
        /// </summary>
        public string Id { get; private set; }
        public string Name { get; private set; }
    }
}
