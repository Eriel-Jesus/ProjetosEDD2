using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetoTransporte
{
    public class Transporte
    {
        public List<Veiculo> frota { get; private set; }
        public List<Garagem> garagens { get; private set; }
        public List<Viagem> viagens { get; private set; }
        public bool jornadaIniciada { get; private set; }
        private int proxIdViagem;

        public Transporte()
        {
            frota = new List<Veiculo>();
            garagens = new List<Garagem>();
            viagens = new List<Viagem>();
            jornadaIniciada = false;
            proxIdViagem = 1;

            // Inicialização do cenário base descrito no contexto (2 garagens e 8 vans)
            garagens.Add(new Garagem(1, "Congonhas"));
            garagens.Add(new Garagem(2, "Guarulhos"));

            for (int i = 1; i <= 8; i++)
            {
                frota.Add(new Veiculo(i, $"VAN-000{i}", 15));
            }
        }

        public bool cadastrarVeiculo(Veiculo v)
        {
            if (jornadaIniciada) return false;
            if (frota.Any(x => x.id == v.id)) return false;

            frota.Add(v);
            return true;
        }

        public bool cadastrarGaragem(Garagem g)
        {
            if (jornadaIniciada) return false;
            if (garagens.Any(x => x.id == g.id)) return false;

            garagens.Add(g);
            return true;
        }

        public bool iniciarJornada()
        {
            if (jornadaIniciada || garagens.Count == 0 || frota.Count == 0)
                return false;

            // Limpa estado anterior
            foreach (var g in garagens) g.esvaziar();
            foreach (var v in frota) v.zerarPassageiros();
            viagens.Clear();
            proxIdViagem = 1;

            // Distribui alternadamente os veículos entre as garagens
            for (int i = 0; i < frota.Count; i++)
            {
                int indiceGaragem = i % garagens.Count;
                garagens[indiceGaragem].estacionar(frota[i]);
            }

            jornadaIniciada = true;
            return true;
        }

        public string encerrarJornada()
        {
            if (!jornadaIniciada) return "A jornada já está encerrada.";

            string relatorio = "=== RELATÓRIO DE ENCERRAMENTO DE JORNADA ===\n";
            int totalGeral = 0;

            foreach (var v in frota)
            {
                relatorio += $"Van #{v.id} ({v.placa}): {v.passageirosTransportados} passageiros transportados\n";
                totalGeral += v.passageirosTransportados;
                v.zerarPassageiros(); // Limpeza dos contadores
            }

            relatorio += $"---------------------------------------------\n";
            relatorio += $"TOTAL GERAL TRANSPORTADO: {totalGeral} passageiros\n";

            // Limpeza das ocorrências das viagens e pilhas
            viagens.Clear();
            foreach (var g in garagens) g.esvaziar();

            jornadaIniciada = false;
            return relatorio;
        }

        public string liberarViagem(int idOrigem, int idDestino)
        {
            if (!jornadaIniciada)
                return "Erro: A jornada diária ainda não foi iniciada.";

            if (idOrigem == idDestino)
                return "Erro: Origem e destino não podem ser iguais.";

            Garagem origem = garagens.FirstOrDefault(g => g.id == idOrigem);
            Garagem destino = garagens.FirstOrDefault(g => g.id == idDestino);

            if (origem == null || destino == null)
                return "Erro: Garagem de origem ou destino não encontrada.";

            if (origem.qtdeVeiculos() == 0)
                return $"Erro: Estacionamento de {origem.local} está vazio. Aguarde o retorno de um veículo.";

            // Retira do topo da pilha de origem e empilha no destino
            Veiculo van = origem.sairVeiculo();
            van.registrarViagem();
            destino.estacionar(van);

            Viagem novaViagem = new Viagem(proxIdViagem++, origem, destino, van);
            viagens.Add(novaViagem);

            return $"Sucesso: {novaViagem}";
        }

        public Garagem buscarGaragem(int id)
        {
            return garagens.FirstOrDefault(g => g.id == id);
        }

        public List<Viagem> filtrarViagens(int idOrigem, int idDestino)
        {
            return viagens.Where(v => v.origem.id == idOrigem && v.destino.id == idDestino).ToList();
        }
    }
}