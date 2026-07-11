using System.ComponentModel.Design;
using MySqlConnector;

Console.ForegroundColor = ConsoleColor.Green;
int opcao, valoremprestimo, clientetelefone;

string nomecliente;

void Menu()
{
    Console.Clear();
    Console.WriteLine("Gerenciamento de Empréstimos - Digital Experts");
    Console.WriteLine("Menu de Opções:");
    Console.WriteLine("1 - Clientes");
    Console.WriteLine("2 - Financeiro");
    Console.WriteLine("3 - Empréstimos pré-calculados");
    Console.WriteLine("4 - Calculadora");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
}

void Clientes()
{
    Console.Clear();
    Console.WriteLine("Opção 1 selecionada: Clientes");
    Console.WriteLine("1 - Adicionar Clientes");
    Console.WriteLine("2 - Remover clientes");
    Console.WriteLine("3 - Listar clientes");
    Console.WriteLine("4 - Voltar ao Menu inicial");

    int opcaoClientes = Convert.ToInt16(Console.ReadLine());

    if(opcaoClientes == 1)
    {
        Console.Clear();
        Console.WriteLine("Digite o nome do cliente: ");
        nomecliente = Console.ReadLine();
        Console.WriteLine("Digite o telefone do cliente: ");
        clientetelefone = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digite o valor do empréstimo: ");
        valoremprestimo = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Adicionando cliente...");
    }
    else if (opcaoClientes == 2)
    {
        Console.Clear();
        Console.WriteLine("Removendo cliente...");
        // Adicione aqui a lógica para remover clientes
    }
    else if (opcaoClientes == 3)
    {
        Console.Clear();
        Console.WriteLine("Listando clientes...");
        // Adicione aqui a lógica para listar clientes
    }
    else if (opcaoClientes == 4)
    {
        Menu();
        opcao = Convert.ToInt16(Console.ReadLine());
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Opção inválida. Tente novamente.");
        Clientes(); // Chama novamente o menu de clientes em caso de opção inválida
    }
 
}


Menu();
opcao = Convert.ToInt16(Console.ReadLine());

switch (opcao)
{
    case 1:
        Clientes();
        break;

    case 2:
        Console.Clear();
        Console.WriteLine("Opção 2 selecionada: Financeiro");
        Console.WriteLine("1 - Adicionar Clientes");
        Console.WriteLine("2 - Remover clientes");
        Console.WriteLine("3 - Listar clientes");
        Console.WriteLine("4 - Voltar ao Menu inicial");
        break;
    case 3:
        Console.Clear();
        Console.WriteLine("Opção 3 selecionada: Empréstimos pré-calculados");
        Console.WriteLine("1 - Adicionar Clientes");
        Console.WriteLine("2 - Remover clientes");
        Console.WriteLine("3 - Listar clientes");
        Console.WriteLine("4 - Voltar ao Menu inicial");
        break;
    case 4:
        Console.Clear();
        Console.WriteLine("Opção 4 selecionada: Calculadora");
        // Adicione aqui a lógica para a opção 4
        break;
    default:
        Console.Clear();
        Console.WriteLine("Opção inválida. Tente novamente.");
        break;
}