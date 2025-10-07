using System;
using System.Collections.Generic;
using System.Globalization;

public abstract class Funcionario
{
    public string Nome { get; set; }
    public double SalarioBase { get; set; }

    public Funcionario(string nome, double salarioBase)
    {
        this.Nome = nome;
        this.SalarioBase = salarioBase;
    }

    public abstract double CalcularSalario();

    public void ExibirDados()
    {
        string tipoFuncionario = this.GetType().Name;
        double salarioFinal = this.CalcularSalario();

        Console.WriteLine($"Nome: {this.Nome}");
        Console.WriteLine($"Tipo: {tipoFuncionario}");
        Console.WriteLine($"Salário Final: {salarioFinal.ToString("C", CultureInfo.GetCultureInfo("pt-BR"))}");
        Console.WriteLine("-------------------------");
    }
}

public class Administrativo : Funcionario
{
    public Administrativo(string nome, double salarioBase) : base(nome, salarioBase) { }

    public override double CalcularSalario()
    {
        return this.SalarioBase * 1.10;
    }
}

public class Tecnico : Funcionario
{
    public Tecnico(string nome, double salarioBase) : base(nome, salarioBase) { }

    public override double CalcularSalario()
    {
        return this.SalarioBase * 1.20;
    }
}

public class Estagiario : Funcionario
{
    public Estagiario(string nome, double salarioBase) : base(nome, salarioBase) { }

    public override double CalcularSalario()
    {
        return this.SalarioBase * 0.50;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Funcionario> listaFuncionarios = new List<Funcionario>();
        Console.WriteLine("--- Sistema de Cadastro de Funcionários (C#) ---");

        while (true)
        {
            try
            {
                Console.WriteLine("\n[1] Cadastrar Funcionário Administrativo");
                Console.WriteLine("[2] Cadastrar Funcionário Técnico");
                Console.WriteLine("[3] Cadastrar Estagiário");
                Console.WriteLine("[0] Sair e Gerar Relatório");

                Console.Write("Escolha uma opção: ");
                int opcao = int.Parse(Console.ReadLine());

                if (opcao == 0)
                {
                    break;
                }

                if (opcao < 1 || opcao > 3)
                {
                    Console.WriteLine("Opção inválida! Tente novamente.");
                    continue;
                }

                Console.Write("Digite o nome do funcionário: ");
                string nome = Console.ReadLine();

                Console.Write("Digite o salário base: R$ ");
                double salarioBase = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                Funcionario novoFuncionario = null;

                switch (opcao)
                {
                    case 1:
                        novoFuncionario = new Administrativo(nome, salarioBase);
                        break;
                    case 2:
                        novoFuncionario = new Tecnico(nome, salarioBase);
                        break;
                    case 3:
                        novoFuncionario = new Estagiario(nome, salarioBase);
                        break;
                }

                if (novoFuncionario != null)
                {
                    listaFuncionarios.Add(novoFuncionario);
                    Console.WriteLine($"Funcionário(a) {nome} cadastrado com sucesso!");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Erro: Por favor, insira um número válido para a opção ou salário.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro inesperado: {ex.Message}");
            }
        }

        if (listaFuncionarios.Count > 0)
        {
            Console.WriteLine("\n\n========================================");
            Console.WriteLine("     RELATÓRIO FINAL DE FUNCIONÁRIOS");
            Console.WriteLine("========================================");

            foreach (var funcionario in listaFuncionarios)
            {
                funcionario.ExibirDados();
            }
        }
        else
        {
            Console.WriteLine("\nNenhum funcionário foi cadastrado.");
        }
    }
}