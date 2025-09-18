using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContaBancaria
{
    public class SeguroDeVida : ITributavel
    {

        // Atributos do Seguro de Vida


        public double CalcularImposto()
        {
            return 50.00; // valor fixo de imposto para seguro de vida
                  
            throw new NotImplementedException();
        }
    }
}
