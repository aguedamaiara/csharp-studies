using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCaixaEletronico2.Data
{
    public class Conta
    {
        public int NumeroConta { get; set; }
        public decimal Saldo { get; set; }

        //construtor
        public Conta(int numeroConta, decimal saldo)
        {
            NumeroConta = numeroConta;
            Saldo = saldo;
        }

        public void Depositar(decimal valor)
        {
            if(valor > 0)
            {
                //Saldo+=valor;
                Saldo = Saldo + valor;
            }
        }
        public bool Sacar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                return true;
            }
            else
            {
                Console.WriteLine("Valor insuficiente para saque");
                return false;
            }
        }
    }
}
