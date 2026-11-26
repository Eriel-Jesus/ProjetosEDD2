using System.Collections.Generic;

namespace ProjetoTransporte
{
    public class Garagem
    {
        public int id { get; set; }
        public string local { get; set; }
        public Stack<Veiculo> veiculos { get; private set; }

        public Garagem(int id, string local)
        {
            this.id = id;
            this.local = local;
            this.veiculos = new Stack<Veiculo>();
        }

        public void estacionar(Veiculo v)
        {
            if (v != null)
            {
                veiculos.Push(v);
            }
        }

        public Veiculo sairVeiculo()
        {
            if (veiculos.Count == 0) return null;
            return veiculos.Pop();
        }

        public int qtdeVeiculos()
        {
            return veiculos.Count;
        }

        public int potencialTransporte()
        {
            int total = 0;
            foreach (var v in veiculos)
            {
                total += v.lotacao;
            }
            return total;
        }

        public void esvaziar()
        {
            veiculos.Clear();
        }
    }
}