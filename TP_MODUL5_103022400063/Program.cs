// See https://aka.ms/new-console-template for more information
class HaloGeneric
{
    public void SapaUser<type>(type X)
    {
        Console.WriteLine("Halo user " + X);
    }
}

class main
{
    static void Main(string[] args)
    {
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<String>("test");
    }
}