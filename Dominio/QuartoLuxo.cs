using System;


namespace PousadaRecanto.Dominio
{
    internal class QuartoLuxo : Quarto
    {
        decimal ValorDoCafe = 30m;
        public QuartoLuxo(int _numero, decimal _valorDiaria) : base(_numero, _valorDiaria) { }

        public override string Tipo => "Luxo";
        public override int CapacidadeMaxima => 3;

        public override decimal CalcularValorHospedagem(int _qtdNoites, int _qtdHospedes)
        {
            decimal valorEstadia = base.CalcularValorHospedagem(_qtdNoites, _qtdHospedes);
            decimal valorCafe = _qtdNoites * _qtdHospedes * ValorDoCafe;


            return valorEstadia + valorCafe;
        }
    }
}

