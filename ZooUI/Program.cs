using ZooClassLibrary;

Animal animal = new Animal("Harry", "Black", 12, 4);
//animal.name = "Harry";
//animal.colour = "Black";
//animal.Age = 12;
//animal.limbcount = 4;

Animal anotherAnimal = new Animal();
anotherAnimal.Name = "Ron";
anotherAnimal.Colour = "Ginger";
anotherAnimal.Age = 12;
anotherAnimal.LimbCount = 4;
Console.WriteLine(anotherAnimal.LimbCount);

Animal wonkyAnimal = new Animal();
wonkyAnimal.Name = "Hermoine";
wonkyAnimal.Colour = "Brown";
wonkyAnimal.Age = 12;
wonkyAnimal.LimbCount = 4;

string message = animal.Eat("Chocolate frogs");
string message2 = anotherAnimal.Eat("Bertie Bott's Every Flavour Beans");

Console.WriteLine(message);
Console.WriteLine(message2);
Console.WriteLine(animal.ToString());
Console.WriteLine(anotherAnimal.ToString());
Console.WriteLine(wonkyAnimal.ToString());

List<Animal> animals = new List<Animal>()
{
    animal,
    anotherAnimal,
    wonkyAnimal,
    new Animal("Fred", "Ginger", 5, 4),
    new Animal("George", "Ginger", 10, 4),
    new Animal("Ginny", "Ginger", 1, 4)
};

Animal HeadMaster = new Animal()
{
    Name = "Dumbledore",
    Colour = "Grey",
    Age = 115,
    LimbCount = 4
};

animals.Add(new Animal("Neville", "Brown", 7, 4));

Penguin pingu = new Penguin();
animals.Add(pingu);
pingu.Name = "Pingu";
pingu.Colour = "Black and White";
pingu.QuiffLength = 12.5;

Console.WriteLine(pingu.Waddle("South", 6));

Elf dobby = new Elf();
animals.Add(dobby);
dobby.Name = "Dobby";
dobby.Colour = "Green";
dobby.EarSize = 15.0;
Console.WriteLine(dobby.Magic("Expelliarmus"));

Elf kreacher = new Elf("Kreacher", "Black", 300, 4, 10.0);
animals.Add(kreacher);

Penguin pongu = new Penguin("Pongu", age: 2, limbCount:4, quiffLength:6.5);
animals.Add(pongu);

foreach (Animal a in animals)
{
    Console.WriteLine(a.Eat("Chocolate frogs"));
    if (a is Elf)
    {
        Elf elves = (Elf)a;
        Console.WriteLine($"{elves.Name} has ear size of {elves.EarSize} cm.");
    }
}



Console.WriteLine($"There are currently {Animal.Count}");

