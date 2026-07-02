class Hochzeit
{ // github.com/Norman-dev-NET/Hochzeit
  static void Main()
  {
    Console.Write("Braut: ");
    string braut = Console.ReadLine();
    Console.Write("Braeutigam: ");
    string braeutigam = Console.ReadLine();

    Console.Write("Leidenschaft der Braut: ");
    string leidenschaftBraut = Console.ReadLine();
    Console.Write("Hobby des Braeutigams: ");
    string material = Console.ReadLine();

    Console.WriteLine("💍 Herzlichen Glückwunsch zur Hochzeit 💍\n");
    
    string liebe = braut + " + " + braeutigam;
    int Luck = 1; int Love = 1;

    Console.WriteLine(liebe + " = Liebe");
    Console.WriteLine("Liebe = " + Love + "\n");
    
    bool vertrauen = true;
    bool zusammenhalt = true;
    Console.WriteLine($"Vertrauen = {vertrauen}");
    Console.WriteLine($"Zusammenhalt = {zusammenhalt}\n");

    string Leidenschaft = leidenschaftBraut;
    if (Leidenschaft == leidenschaftBraut) {
      Console.WriteLine("Leidenschaft = Reiten");
      Console.WriteLine("Freiheit++;");
    }

    Console.WriteLine($"\nMaterial = {material}");
    Console.WriteLine("Ehe = Handwerk.Erschaffen(Material);");
    Console.WriteLine("// stabil & beständig – genau wie eure Liebe\n");

    Console.WriteLine("Eure Zukunft:\n");

    while(true) {
      GlücklichSein(ref Luck);
      Lachen(ref Luck);
      GemeinsameZeitGenießen(ref Love);
      Console.WriteLine();
      Thread.Sleep(1000);
    }
  }

  static void GlücklichSein(ref int luck) {
    Console.WriteLine($"Seid immer glücklich zusammen!\nGlück = {luck}"); luck++;
  }
  static void Lachen(ref int luck) {
    Console.WriteLine($"Vergesst nie gemeinsam zu lachen!\nGlück = {luck}"); luck++;
  }

  static void GemeinsameZeitGenießen(ref int love) {
    Console.WriteLine($"Genießt jeden Moment eures gemeinsamen Lebens!\nLove = {love}"); love++;
  }
}