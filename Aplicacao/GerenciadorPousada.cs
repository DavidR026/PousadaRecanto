using System;
using System.Collections.Generic;
using PousadaRecanto.Dominio;

namespace PousadaRecanto.Aplicacao
{
    internal class GerenciadorPousada
    {
        private readonly List<Quarto> _quartos = new List<Quarto>();
        private readonly List<Hospedagem> _hospedagens = new List<Hospedagem>();

        public void CadastrarQuarto(Quarto QuartoAtual)
        {
            if (QuartoAtual == null)
                throw new ArgumentException("Informe o quarto. ");

            foreach (Quarto quartoCadastrado in _quartos) {
                if (quartoCadastrado.Numero == QuartoAtual.Numero)
                    throw new InvalidOperationException($"Já existe um quarto com o número {QuartoAtual.Numero}");
            }
            _quartos.Add(QuartoAtual);
        }
        private Quarto BuscarQuarto(int NumeroBuscado) {
            foreach (Quarto QuartoNaLista in _quartos)
                if (QuartoNaLista.Numero == NumeroBuscado)
                    return QuartoNaLista;

            throw new InvalidOperationException($"Quarto {NumeroBuscado} não encontrado.");
        }
        private bool CpfPossuiHospedagemAtiva(string CPFBuscado)
        {
            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa && HospedagemNaLista.Hospede.Cpf == CPFBuscado)
                    return true;
            return false;
        }
        private Hospedagem BuscarHospedagemAtiva(int NumeroQuarto) {
            BuscarQuarto(NumeroQuarto);

            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa && HospedagemNaLista.Quarto.Numero == NumeroQuarto)
                    return HospedagemNaLista;

            throw new InvalidOperationException($"O quarto {NumeroQuarto} não possui hospedagem ativa");
        }
        public List<Quarto> ListarQuartos() {
            return new List<Quarto>(_quartos);
        }
        public List<Hospedagem> ListarHospedagensAtivas()
        {
            List<Hospedagem> SomenteAtivas = new List<Hospedagem>();

            foreach (Hospedagem HospedagemNaLista in _hospedagens)
                if (HospedagemNaLista.Ativa)
                    SomenteAtivas.Add(HospedagemNaLista);

            return SomenteAtivas;
        }

    }
}
