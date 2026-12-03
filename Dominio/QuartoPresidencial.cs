using System;

namespace PousadaRecanto.Dominio
{
    internal class QuartoPresidencial : Quarto
    {
        private const int HospedesInclusos = 2;
        private const decimal ValorHospedeExtraPorNoite = 80m;
        private const int NoitesParaDesconto = 5;
        private const decimal PercentualDesconto = 0.10m;

        public QuartoPresidencial(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }


        public override string Tipo => "Presidencial";

        public override int CapacidadeMaxima => 4;

        public override decimal CalcularValorHospedagem(int _noites, int _qtdHospedes)
        {
            decimal valorFinal;
            decimal valorBase = base.CalcularValorHospedagem(_noites, _qtdHospedes);

            int HospedesExtras = _qtdHospedes - HospedesInclusos;

            if (HospedesExtras > 0)
            {
                valorFinal = valorBase + (HospedesExtras * ValorHospedeExtraPorNoite * _noites);
            }
            else
            {
                valorFinal = valorBase;
            }

            if (_noites >= NoitesParaDesconto)
            {
                valorFinal = valorFinal - (valorFinal * PercentualDesconto);
            }


            return valorFinal;
        }

    }
}
