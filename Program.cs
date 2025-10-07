using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    struct Paciente
    {
        public string nome;
        public int idade;
        public string cpf;
        public bool preferencial;
    }

    static Paciente[] fila = new Paciente[15];
    static int total = 0;

    static void Main()
    {
        string opcao;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1 - Cadastrar paciente");
            Console.WriteLine("2 - Listar pacientes");
            Console.WriteLine("3 - Atender paciente");
            Console.WriteLine("4 - Alterar paciente");
            Console.WriteLine("q - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = Console.ReadLine().ToLower();

            switch (opcao)
            {
                case "1":
                    CadastrarPaciente();
                    break;
                case "2":
                    ListarFila();
                    break;
                case "3":
                    AtenderPaciente();
                    break;
                case "4":
                    AlterarPaciente();
                    break;
                case "q":
                    Console.WriteLine("Encerrando o sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

        } while (opcao != "v");
    }

    static void CadastrarPaciente()
    {
        if (total >= 15)
        {
            Console.WriteLine("Fila cheia!");
            return;
        }

        Paciente p;

        Console.Write("Nome: ");
        p.nome = Console.ReadLine();

        Console.Write("Idade: ");
        p.idade = int.Parse(Console.ReadLine());

        Console.Write("CPF: ");
        p.cpf = Console.ReadLine();

        p.preferencial = p.idade >= 60;

        if (p.preferencial)
        {
            // Insere o paciente preferencial no início da fila
            for (int i = total; i > 0; i--)
            {
                fila[i] = fila[i - 1];
            }
            fila[0] = p;
        }
        else
        {
            fila[total] = p;
        }

        total++;
        Console.WriteLine("Paciente cadastrado com sucesso!");
    }

    static void ListarFila()
    {
        if (total == 0)
        {
            Console.WriteLine("Fila vazia.");
            return;
        }

        Console.WriteLine("\n--- Fila de Pacientes ---");
        for (int i = 0; i < total; i++)
        {
            string status = fila[i].preferencial ? " (Preferencial)" : "";
            Console.WriteLine($"{i + 1}. {fila[i].nome} - {fila[i].idade} anos - CPF: {fila[i].cpf}{status}");
        }
    }

    static void AtenderPaciente()
    {
        if (total == 0)
        {
            Console.WriteLine("Nenhum paciente na fila.");
            return;
        }

        Console.WriteLine($"Atendendo: {fila[0].nome}");

        for (int i = 1; i < total; i++)
        {
            fila[i - 1] = fila[i];
        }

        total--;
    }

    static void AlterarPaciente()
    {
        if (total == 0)
        {
            Console.WriteLine("Fila vazia.");
            return;
        }

        ListarFila();
        Console.Write("Digite o número do paciente a alterar: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= total)
        {
            Console.WriteLine("Paciente inválido.");
            return;
        }

        Paciente p = fila[index];

        Console.Write($"Novo nome ({p.nome}): ");
        string nome = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(nome)) p.nome = nome;

        Console.Write($"Nova idade ({p.idade}): ");
        string idadeStr = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(idadeStr)) p.idade = int.Parse(idadeStr);

        Console.Write($"Novo CPF ({p.cpf}): ");
        string cpf = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(cpf)) p.cpf = cpf;

        p.preferencial = p.idade >= 60;

        // Remove o antigo da fila
        for (int i = index; i < total - 1; i++)
        {
            fila[i] = fila[i + 1];
        }
        total--;

        // Reinsere com prioridade correta
        if (p.preferencial)
        {
            for (int i = total; i > 0; i--)
            {
                fila[i] = fila[i - 1];
            }
            fila[0] = p;
        }
        else
        {
            fila[total] = p;
        }

        total++;
        Console.WriteLine("Paciente alterado com sucesso!");
    }
}
