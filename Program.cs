//Screen Sound
using System.ComponentModel;
using System.Text.Json.Nodes;

string mensagemDeBoasVindas = "Boas vindas ao Screen Sound";
List<string> ListaDasBandas = new List<string> {"U2", "The Beatles", "Calipso" }; // Criando uma lista vazia

void ExibirLogo()
{
    Console.WriteLine(@"

    
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
    ");
    Console.WriteLine(mensagemDeBoasVindas);
}

void ExibirOpcoesDoMenu()
{
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a media de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opcao: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

    switch (opcaoEscolhidaNumerica)
    {
        case 1: RegistrarBanda();
            break;
        case 2: ExibirBandas();
            break;
        case 3:
            Console.WriteLine($"Voce escolheu a opcao {opcaoEscolhidaNumerica}");
            break;
        case 4:
            Console.WriteLine($"Voce escolheu a opcao {opcaoEscolhidaNumerica}");
            break;
        case -1:
            Console.WriteLine("Tchau tchau :)");
            break;
        default: Console.WriteLine("Opcao invalida!");
            break;
    }

    void RegistrarBanda()
    {
        Console.Clear();
        Console.WriteLine("***********************");
        Console.WriteLine("Registro de Bandas");
        Console.WriteLine("***********************\n");
        Console.Write("Digite o nome da banda que deseja: ");
        string nomeDaBanda = Console.ReadLine()!;
        ListaDasBandas.Add(nomeDaBanda); // Adicionando uma banda na lista
        Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso!");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }

    void ExibirBandas()
    {
        Console.Clear();
        Console.WriteLine("************************************");
        Console.WriteLine("Exibindo todas as bandas registradas");
        Console.WriteLine("************************************\n");
        //for (int i = 0; i < ListaDasBandas.Count; i++)
        //{
        //    Console.WriteLine($"Banda: {ListaDasBandas[i]}");
        //}

        foreach (string banda in ListaDasBandas)
        {
            Console.WriteLine($"Banda: {banda}");
        }
        Console.WriteLine("\nPara continuar digite qualquer tecla CTRL");
        Console.ReadKey(); // Conceito ao digitar qualquer tecla va para o menu principal
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}

ExibirOpcoesDoMenu();
