string msgmUsu, MMtoner;
Console.WriteLine("Usuário, o que voce pensa sobre esse programa aqui?");
msgmUsu = Console.ReadLine()!;

MMtoner = $"{msgmUsu.Remove(10)}... NÃO, CALMA AI.\nTô nervoso";

Console.WriteLine(MMtoner);