internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Atividade 01");
        List<string> tarefa = new List<string>();
        tarefa.Add("Acordar");
        tarefa.Add("Jogar Roblox");
        tarefa.Add("Almoçar");
        tarefa.Add("Estudar");
        tarefa.Add("Dormir");

        tarefa.Insert(2, "Jogar bola");

        tarefa[4] = "Assistir Ismeiow ";

        bool achou = tarefa.Contains("Jogar Roblox");

        if (achou)
            Console.WriteLine("\nA tarefa foi encontrada na lista.");
        else
            Console.WriteLine("\nA tarefa não foi encontrada na lista.");

        tarefa.Remove("Dormir");

        foreach (string item in tarefa)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("Atividade 02");

        Dictionary<string, string> agenda = new Dictionary<string, string>();

        agenda.Add("Anna", "11111111");
        agenda.Add("Bia", "22222222");
        agenda.Add("Babagey", "33333333");
        agenda.Add("Yas", "44444444");
        agenda.Add("Rayenne", "55555555");
        foreach (var item in agenda)
        {
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        agenda["Bia"] = "66666666";
        Console.WriteLine($"\nO telefone alterado é: {agenda["Bia"]}");

        string procurarNome;
        bool achouNome = agenda.TryGetValue("Maria", out procurarNome);

        if (achouNome)
            Console.WriteLine($"\nO nome foi encontrado na agenda | {procurarNome}");
        else
            Console.WriteLine($"\nO nome não foi encontrado na agenda.");

        agenda.Remove("Rayenne");

        foreach (var item in agenda)
        {
            Console.WriteLine($"Chave: {item.Key}, Valor: {item.Value}");
        }

        Console.WriteLine("Atividade 03");

        Queue<string> fila = new Queue<string>();
        fila.Enqueue("Bia");
        fila.Enqueue("Anna");
        fila.Enqueue("Babagey");
        fila.Enqueue("Yas");
        fila.Enqueue("Rayenne");

        string primeiroFila = fila.Dequeue();
        Console.WriteLine($"\n{primeiroFila} é o primeiro,e saiu da fila\n");
        foreach (var pessoa in fila)
        {
            Console.WriteLine(pessoa);
        }
        Console.WriteLine("Atividade 04");


    }
}