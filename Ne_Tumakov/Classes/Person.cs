namespace PersonClass
{
    class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public Person(string name, string hobby)
        {
            Name = name;
            Hobby = hobby;
        }
    }
}
