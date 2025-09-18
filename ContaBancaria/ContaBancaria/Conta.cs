using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaBancaria
{
    public class Conta
    {   //acessivel pela classe base e por classes derivadas /filhas

        protected double _saldo;

        public string? Numero { get; set; }

        public string? Titular { get; set; }

        public decimal Saldo { get; set; }


        //Construtor
        public Conta(string numero, string titular, decimal saldo)
        {
            Numero = numero;
            Titular = titular;
            Saldo = saldo;
        }


        //Metodos 

        public void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine($"Depósito de {valor:C} realizado com sucesso.");
            }
            else
            {
                Console.WriteLine("Valor de depósito inválido. Deve ser maior que zero.");
            }
        }

        public virtual void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("Valor deve ser positivo");
            }
            if (valor > Saldo)
            {
                throw new SaldoInsuficienteException();
            }
            Saldo -= valor;

        }
 
            //if (valor >= 0)
            //{Saldo = Saldo - valor;
            //    Console.WriteLine($"Saque de {valor:C} realizado com sucesso. Saldo atual: {Saldo:C}");
            //}
            //else
            //{
            //    Console.WriteLine("Valor de saque inválido. Deve ser maior ou igual a zero.");
            //}

        }



        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo atual: {Saldo:C}");
        }
    }
}
