using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Pagamentos
{
    internal class Pagamento
    {
        public double Valor;
        public DateTime Data;

        public void PegarData()
        {
            Console.WriteLine("Digite o valor da compra");
            Data = DateTime.Parse(Console.ReadLine());
        }

        public void PegarValor()
        {
            Console.WriteLine("Digite a data:");
            Valor = double.Parse(Console.ReadLine());
        }
        virtual public void Processar()
        {
            PegarValor();
            PegarData();
            Console.WriteLine("Iniciando pagamento");
        }
    }
}
