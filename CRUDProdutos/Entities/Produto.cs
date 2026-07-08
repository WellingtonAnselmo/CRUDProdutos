using System;
using System.Collections.Generic;
using System.Text;

namespace CRUDProdutos.Entities
{
    /// <summary>
    /// Modelagem da Classe Produto.
    /// </summary>
    public class Produto
    {
        #region Propriedades
        public Guid Id { get; set; } = Guid.NewGuid();
        public String Nome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public DateTime DataHoraCadastro { get; set; } = DateTime.Now;
        public Decimal Preco { get; set; }
        #endregion
    }
}
