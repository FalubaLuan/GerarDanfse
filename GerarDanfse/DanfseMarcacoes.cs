// Marcações de conferência do DANFSe: DIVERGÊNCIAS (vermelho) e ATENÇÕES (amarelo).
//
// Cada marcação gera uma LISTRA horizontal com a mensagem no rodapé da última página
// e destaca, com a mesma cor, os campos informados — cada campo marcado recebe
// um selo com o código da marcação (D1, D2… para divergências; A1, A2… para atenções).

using System.Collections.Generic;
using System.Linq;

namespace GerarDanfse
{
    /// <summary>Uma divergência ou atenção: a mensagem e os campos do DANFSe que ela marca.</summary>
    public sealed class DanfseMarcacao
    {
        /// <summary>Texto exibido na listra do rodapé.</summary>
        public string Mensagem { get; set; } = "";

        /// <summary>Campos destacados com a cor da marcação. Pode ser vazio (só a listra).</summary>
        public List<DanfseCampo> Campos { get; set; } = new List<DanfseCampo>();

        public DanfseMarcacao() { }

        public DanfseMarcacao(string mensagem, params DanfseCampo[] campos)
        {
            Mensagem = mensagem ?? "";
            Campos = campos?.ToList() ?? new List<DanfseCampo>();
        }
    }

    /// <summary>
    /// Campos do DANFSe que podem ser marcados. Os blocos de pessoa usam faixas numéricas
    /// fixas (base + deslocamento) — não altere os valores.
    /// </summary>
    public enum DanfseCampo
    {
        // ── Cabeçalho / dados da NFS-e ──
        ChaveAcesso = 1,
        NumeroNfse,
        CompetenciaNfse,
        DataHoraEmissaoNfse,
        NumeroDps,
        SerieDps,
        DataHoraEmissaoDps,
        EmitenteNfse,
        SituacaoNfse,
        Finalidade,

        // ── Prestador / Fornecedor (base 100) ──
        PrestadorCnpjCpf = 100,
        PrestadorInscricaoMunicipal = 101,
        PrestadorTelefone = 102,
        PrestadorNome = 103,
        PrestadorMunicipio = 104,
        PrestadorCodigoIbgeCep = 105,
        PrestadorEndereco = 106,
        PrestadorEmail = 107,
        PrestadorSimplesNacional = 108,
        PrestadorRegimeApuracaoSN = 109,

        // ── Tomador / Adquirente (base 200) ──
        TomadorCnpjCpf = 200,
        TomadorInscricaoMunicipal = 201,
        TomadorTelefone = 202,
        TomadorNome = 203,
        TomadorMunicipio = 204,
        TomadorCodigoIbgeCep = 205,
        TomadorEndereco = 206,
        TomadorEmail = 207,

        // ── Destinatário da Operação (base 300; não tem Inscrição Municipal) ──
        DestinatarioCnpjCpf = 300,
        DestinatarioTelefone = 302,
        DestinatarioNome = 303,
        DestinatarioMunicipio = 304,
        DestinatarioCodigoIbgeCep = 305,
        DestinatarioEndereco = 306,
        DestinatarioEmail = 307,

        // ── Intermediário da Operação (base 400) ──
        IntermediarioCnpjCpf = 400,
        IntermediarioInscricaoMunicipal = 401,
        IntermediarioTelefone = 402,
        IntermediarioNome = 403,
        IntermediarioMunicipio = 404,
        IntermediarioCodigoIbgeCep = 405,
        IntermediarioEndereco = 406,
        IntermediarioEmail = 407,

        // ── Serviço Prestado ──
        CodigoTributacao = 500,
        CodigoNbs,
        LocalPrestacao,
        DescricaoCodigoTributacao,
        DescricaoServico,

        // ── Tributação Municipal (ISSQN) ──
        TipoTributacaoIssqn = 600,
        MunicipioIncidenciaIssqn,
        RegimeEspecialIssqn,
        TipoImunidadeIssqn,
        SuspensaoIssqn,
        NumeroProcessoSuspensao,
        BeneficioMunicipal,
        CalculoBeneficioMunicipal,
        TotalDeducoesReducoes,
        DescontoIncondicionadoIssqn,
        BaseCalculoIssqn,
        AliquotaIssqn,
        RetencaoIssqn,
        IssqnApurado,

        // ── Tributação Federal (exceto CBS) ──
        Irrf = 700,
        ContribuicaoPrevidenciariaRetida,
        ContribuicoesSociaisRetidas,
        Pis,
        Cofins,
        DescricaoContribSociaisRetidas,

        // ── Tributação IBS/CBS ──
        CstClassTrib = 800,
        IndicadorOperacaoIbsCbs,
        ExclusoesReducoesBcIbsCbs,
        BaseCalculoIbsCbs,
        ReducaoAliquotaIbsCbs,
        AliquotaIbs,
        AliquotaEfetivaMunicipalIbs,
        ValorMunicipalIbs,
        AliquotaEfetivaEstadualIbs,
        ValorEstadualIbs,
        ValorTotalIbs,
        AliquotaCbs,
        AliquotaEfetivaCbs,
        ValorTotalCbs,

        // ── Valor Total da NFS-e ──
        ValorServico = 900,
        DescontoIncondicionado,
        DescontoCondicionado,
        TotalRetencoes,
        ValorLiquido,
        TotalIbsCbs,
        ValorLiquidoIbsCbs,

        // ── Informações Complementares (quadro inteiro) ──
        InformacoesComplementares = 1000,
    }
}
