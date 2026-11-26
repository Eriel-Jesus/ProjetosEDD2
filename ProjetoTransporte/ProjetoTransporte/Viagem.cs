using System;

namespace ProjetoTransporte
{
    public class Viagem
    {
        public int id { get; set; }
        public Garagem origem { get; set; }
        public Garagem destino { get; set; }
        public Veiculo veiculo { get; set; }
        public int passageiros { get; set; }
        public DateTime dataHora { get; set; }

        public Viagem(int id, Garagem origem, Garagem destino, Veiculo veiculo)
        {
            this.id = id;
            this.origem = origem;
            this.destino = destino;
            this.veiculo = veiculo;
            this.passageiros = veiculo.lotacao;
            this.dataHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Viagem #{id} | {dataHora:HH:mm:ss} | {origem.local} -> {destino.local} | Van #{veiculo.id} ({passageiros} pass.)";
        }
    }
}