using System;

namespace PousadaRecanto.Dominio {
    internal abstract class Quarto
    {
        private const int MaximoNoites = 30;

        public int Numero { get; private set; }

        public decimal ValorDiaria { get; private set; }

        public StatusQuarto Status { get; private set; }

        public abstract string Tipo { get; }

        public abstract int CapacidadeMaxima { get; }

        protected Quarto(int _numero, decimal _valorDiaria)
        {
            if (Numero <= 0)
                throw new ArgumentException("O número do quarto deve ser maior que 0.");

            if (ValorDiaria < 0)
                throw new ArgumentException("O valor da diária deve ser 0 ou maior.");

            Numero = _numero;
            ValorDiaria = _valorDiaria;
            Status = StatusQuarto.Disponivel;
        }


        public bool ComportaHospedes(int _qtdHospedes)
        {
            return _qtdHospedes >= 1 && _qtdHospedes <= CapacidadeMaxima;
        }

        public void ValidarHospedagem(int _noites, int _qtdHospedes)
        {
            if (ComportaHospedes(_qtdHospedes) == false)
                throw new ArgumentException("O quarto não funciona com essa capacidade");

            if (_noites < 1 || _noites > MaximoNoites)
                throw new ArgumentException($"O número de noites deve ser entre 1 e {MaximoNoites}");
        }

        public virtual decimal CalcularValorHospedagem(int _noites, int _qtdHospedes)
        {
            ValidarHospedagem(_noites, _qtdHospedes);
            return ValorDiaria * _noites;
        }

        public void Ocupar()
        {
            if (Status != StatusQuarto.Disponivel)
                throw new InvalidOperationException($"O quarto {Numero} não está disponivel");

            Status = StatusQuarto.Ocupado;
        }

        public void Liberar()
        {
            if (Status != StatusQuarto.Ocupado)
                throw new InvalidOperationException($"O quarto {Numero} não está ocupado");

            Status = StatusQuarto.EmLimpeza;
        }

        public void ConcluirLimpeza()
        {
            if (Status != StatusQuarto.EmLimpeza)
                throw new InvalidOperationException($"O quarto {Numero} não está em limpeza");

            Status = StatusQuarto.Disponivel;


        }
    }
}


