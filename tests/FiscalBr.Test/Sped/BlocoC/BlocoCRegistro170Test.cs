using FiscalBr.Common.Sped;

namespace FiscalBr.Test.Sped.BlocoC
{
    public class BlocoCRegistro170Test
    {
        [Fact]
        public void QuantidadeOmitidaMantemAUnidadeNoCampoSeguinte()
        {
            var item = new EFDFiscal.BlocoC.RegistroC170
            {
                NumItem = 1, CodItem = "1", Unid = "UN", Cfop = 1202, CstIcms = 0
            };
            string[] Campos() => item.EscreverCampos(new DateTime(2026, 12, 1)).Split('|');

            item.Qtd = 2.5m;
            var preenchido = Campos();
            Assert.Equal(2.5m, decimal.Parse(preenchido[5], CultureInfo.GetCultureInfo("pt-BR")));
            item.QtdEscriturada = null;
            var omitido = Campos();
            Assert.Equal(string.Empty, omitido[5]);
            Assert.Equal("UN", omitido[6]);
            Assert.Equal(preenchido.Length, omitido.Length);
        }
    }
}
