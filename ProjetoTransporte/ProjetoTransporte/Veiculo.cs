namespace ProjetoTransporte
{
    public class Veiculo
    {
        public int id { get; set; }
        public string placa { get; set; }
        public int lotacao { get; set; }
        public int passageirosTransportados { get; private set; }

        public Veiculo(int id, string placa, int lotacao)
        {
            this.id = id;
            this.placa = placa;
            this.lotacao = lotacao;
            this.passageirosTransportados = 0;
        }

        public void registrarViagem()
        {
            // Como o veículo só sai com lotação completa, soma a capacidade máxima
            this.passageirosTransportados += this.lotacao;
        }

        public void zerarPassageiros()
        {
            this.passageirosTransportados = 0;
        }

        public override string ToString()
        {
            return $"Van #{id} [{placa}] - Lotação: {lotacao} lugares";
        }
    }
}