using FiscalBr.Common.Sped;

namespace FiscalBr.Test.Sped.BlocoD
{
    public class BlocoDRegistro130Test
    {
        [Fact]
        public void EscreveOsSeisValoresDoFreteComDuasCasas()
        {
            var frete = new EFDFiscal.BlocoD.RegistroD130
            {
                CodMunOrig = "1100205", CodMunDest = "1100049",
                VlLiqFrt = 100.10m, VlSecCat = 2.20m, VlDesp = 3.30m,
                VlPedg = 4.40m, VlOut = 5.50m, VlFrt = 115.50m
            };

            var campos = frete.EscreverCampos(new DateTime(2026, 12, 1)).Split('|');
            Assert.Equal(new[] { "100,10", "2,20", "3,30", "4,40", "5,50", "115,50" },
                campos.Skip(8).Take(6).ToArray());
        }
    }
}
