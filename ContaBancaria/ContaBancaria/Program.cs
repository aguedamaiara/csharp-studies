
using System;
using System.ComponentModel;
using ContaBancaria;
using static ContaBancaria.ContaPoupanca;
using ContaCorrente = ContaBancaria.ContaCorrente;

Console.WriteLine("Bem-vindo ao sistema de contas bancárias!");
Console.WriteLine("_______________________________________");

//Criar os objetos
ContaCorrente contaCorrente = new ContaCorrente("CC-001", "João Silva", 1000m, 500);
ContaPoupanca contaPoupanca = new ContaPoupanca("CP-002", "Maria Oliveira", 2000m, 5.0m);


Conta conta1 = new Conta("001", "Vinicius", 1000.0m);

var seguro = new SeguroDeVida();


////lista do tipo interface
//List<ITributavel> listaDeTributaveis = new List<ITributavel>();

//listaDeTributaveis.Add(contaCorrente);
//listaDeTributaveis.Add(seguro);
////listaDeTributaveis.Add(contaPoupanca);

//Console.WriteLine("Calculando impostos de todos os tributáveis:");
//double totalImpostos = 0;
//foreach (var item in listaDeTributaveis)
//{
//    double tributodoItem = item.CalcularImposto();
//    totalImpostos += tributodoItem;
//    Console.WriteLine($"Tributo para o item {item.GetType().Name} : {tributodoItem}");
//}
//Console.WriteLine($"Total de impostos: {totalImpostos}");





//List<Conta> todasAsContas = new List<Conta>();

//todasAsContas.Add(new ContaCorrente("001", "Vinicius", 1000, 500));
//todasAsContas.Add(new ContaPoupanca("002", "Maria", 2000, 5.0m));

//double valorSaque = 1600;

//foreach (Conta conta in todasAsContas)
//{
//    Console.WriteLine($"Tentando sacar {valorSaque:C} da conta {conta.Numero} de {conta.Titular}");
//    conta.ExibirSaldo();
//    conta.Sacar((decimal)valorSaque);
//    conta.ExibirSaldo();
//}


//Conta contaVini = new Conta("1001","Vinicius", 1000.0m);
//Conta contaMaria = new Conta("2002", "Maria", 500.0m);

//contaVini.ExibirSaldo();
//contaMaria.ExibirSaldo();
// contaMaria._saldo = 600.0m; // Acesso direto ao campo privado, não recomendado
//contaMaria.Depositar(100.0m); // Usando o método Depositar para atualizar o saldo



//Console.WriteLine(" Operaç~pes com conta corrente...");
//ContaCorrente cc1 = new ContaCorrente("001", "Vinicius", 1000.0m);
//cc1.ExibirSaldo();
//cc1.Depositar(200.0m);
//cc1.ExibirSaldo();
//cc1.Sacar(150.0m);
//cc1.ExibirSaldo();

//Console.WriteLine("\n-----------------------------------------------------\n");

//// Criando e usando uma Conta Poupança
//Console.WriteLine(">>> Operações em Conta Poupança <<<");
//ContaPoupanca cp = new ContaPoupanca("CP-001", "José Santos", 5000, 5); // 5% de juros
//cp.ExibirSaldo();
//cp.Sacar(1000);
//// Usando o método específico da Conta Poupança
//cp.AdcionarJuros();
//cp.ExibirSaldo();

