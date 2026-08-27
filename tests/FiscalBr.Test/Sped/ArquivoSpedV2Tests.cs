using System;
using System.Collections.Generic;
using System.Linq;
using FiscalBr.Common.Sped.Enums;
using B0 = FiscalBr.EFDFiscal.Bloco0;

namespace FiscalBr.Test.Sped
{
    /// <summary>
    ///     Cobre os problemas relatados na issue #147:
    ///     recursão infinita nos formatadores e GerarLinhas() sem gerar nenhuma linha.
    /// </summary>
    public class ArquivoSpedV2Tests
    {
        private static ArquivoEFDFiscalV2 CriarArquivoComBloco0()
        {
            var arquivo = new ArquivoEFDFiscalV2(
                "FiscalBrOffice",
                "00000000000191",
                "oi@fiscalbr.com"
                );

            arquivo.Bloco0 = new B0
            {
                Reg0000 = new B0.Registro0000
                {
                    CodVer = CodVersaoSpedFiscal.V20,
                    CodFin = IndCodFinalidadeArquivo.RemessaArquivoOriginal,
                    DtIni = new DateTime(2026, 1, 1),
                    DtFin = new DateTime(2026, 1, 31),
                    Nome = "EMPRESA TESTE LTDA",
                    Cnpj = "00000000000191",
                    Uf = "SP",
                    Ie = "111111111111",
                    CodMun = "3550308",
                    IndPerfil = IndPerfilArquivo.A,
                    IndAtiv = TipoAtivSpedFiscal.Outros
                },
                Reg0001 = new B0.Registro0001(true)
                {
                    Reg0200s = new List<B0.Registro0200>
                    {
                        new B0.Registro0200("001", "PRODUTO TESTE", "UN", IndTipoItem.MercadoriaRevenda)
                        {
                            AliqIcms = 18m,
                            Reg0205s = new List<B0.Registro0205>
                            {
                                new B0.Registro0205
                                {
                                    DescrAntItem = "PRODUTO ANTIGO",
                                    DtIni = new DateTime(2025, 1, 1),
                                    DtFin = new DateTime(2025, 12, 31)
                                }
                            }
                        }
                    }
                },
                Reg0990 = new B0.Registro0990 { QtdLin0 = 5 }
            };

            return arquivo;
        }

        [Fact]
        public void FormatarCampoDecimalComCasasNaoDeveRecursarInfinitamente()
        {
            var arquivo = new ArquivoEFDFiscalV2();

            Assert.Equal("1234,50", arquivo.FormatarCampoDecimal(1234.5m, 2));
            Assert.Equal("1234,500", arquivo.FormatarCampoDecimal(1234.5m, 3));
            Assert.Equal("1235", arquivo.FormatarCampoDecimal(1234.5m, 0));
        }

        [Fact]
        public void FormatarCampoDecimalSemCasasNaoDeveRecursarInfinitamente()
        {
            var arquivo = new ArquivoEFDFiscalV2();

            Assert.Equal("1234,50", arquivo.FormatarCampoDecimal(1234.5m));
            Assert.Equal("0,00", arquivo.FormatarCampoDecimal(decimal.Zero));
            Assert.Equal(string.Empty, arquivo.FormatarCampoDecimal((decimal?)null));
        }

        [Fact]
        public void FormatarCampoIntNaoDeveRecursarInfinitamente()
        {
            var arquivo = new ArquivoEFDFiscalV2();

            Assert.Equal("7", arquivo.FormatarCampoInt(7));
            Assert.Equal("00007", arquivo.FormatarCampoInt(7, 5));
            Assert.Equal(string.Empty, arquivo.FormatarCampoInt((int?)null));
        }

        [Fact]
        public void PreencherCampoDecimalOpcionalSemValorDeveRetornarVazio()
        {
            var arquivo = new ArquivoEFDFiscalV2();

            var campo = arquivo.PreencherCampo(
                string.Empty,
                Constantes.ArquivoDigital.Sped.TipoInformacao.CodeOrNumber,
                Constantes.ArquivoDigital.Sped.TipoInformacao.NullableDecimal,
                6, 2, false);

            Assert.Equal(string.Empty, campo);
        }

        [Fact]
        public void GerarLinhasDeveEscreverOsRegistrosDosBlocos()
        {
            var arquivo = CriarArquivoComBloco0();

            arquivo.GerarLinhas();

            Assert.NotEmpty(arquivo.Linhas);
            Assert.Contains(arquivo.Linhas, l => l.StartsWith("|0000|"));
            Assert.Contains(arquivo.Linhas, l => l.StartsWith("|0001|"));
            Assert.Contains(arquivo.Linhas, l => l.StartsWith("|0200|"));
            Assert.Contains(arquivo.Linhas, l => l.StartsWith("|0205|"));
            Assert.Contains(arquivo.Linhas, l => l.StartsWith("|0990|"));
        }

        [Fact]
        public void GerarLinhasDeveRespeitarAOrdemDosRegistros()
        {
            var arquivo = CriarArquivoComBloco0();

            arquivo.GerarLinhas();

            var ordem = arquivo.Linhas.Select(l => l.Split('|')[1]).ToArray();

            Assert.Equal(new[] { "0000", "0001", "0200", "0205", "0990" }, ordem);
        }

        [Fact]
        public void GerarLinhasNaoDeveDeixarQuebraDeLinhaNoFimDoRegistro()
        {
            var arquivo = CriarArquivoComBloco0();

            arquivo.GerarLinhas();

            Assert.All(arquivo.Linhas, l => Assert.EndsWith("|", l));
        }

        [Fact]
        public void GerarLinhasDeveFormatarDecimalComAsCasasDoLeiaute()
        {
            var arquivo = CriarArquivoComBloco0();

            arquivo.GerarLinhas();

            var linha0200 = arquivo.Linhas.Single(l => l.StartsWith("|0200|"));

            // ALIQ_ICMS: campo N com 2 casas decimais.
            Assert.Contains("|18,00|", linha0200);
        }
    }
}
