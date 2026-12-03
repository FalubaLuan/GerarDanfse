# DANFSe v2.0

Gerador de **DANFSe (Documento Auxiliar da NFS-e)** em **C#/.NET**.

Gera o DANFSe em PDF a partir do XML da **NFS-e do Leiaute Nacional**, seguindo a **Nota Técnica nº 008 (SE/CGNFS-e)** e o layout oficial do Portal Nacional.

---

## Recursos

- Geração de DANFSe em PDF
- Compatível com o XML da NFS-e do Leiaute Nacional
- Layout conforme o modelo oficial do Portal Nacional
- Geração automática do QR Code
- Marca d'água para notas canceladas
- Modo **Auditoria**, exibindo a tag XML correspondente a cada campo
- Destaque visual para retenções
- Canhoto destacável
- Quebra automática de página entre grupos
- Suporte aos blocos **IBS/CBS** da Reforma Tributária

---

## Instalação

Instale o pacote:

```bash
dotnet add package GerarDanfse --version 1.0.4
```

A biblioteca utiliza os seguintes pacotes:

- PDFsharp 6.x
- QRCoder

> **Obs.:** essas dependências são instaladas automaticamente pelo NuGet.

---

## Uso

### Geração básica

Para a maioria dos casos, basta informar o XML.

```csharp
var xml = File.ReadAllText("nfse.xml");

byte[] pdf = DanfseGenerator.Gerar(xml, new DanfseDeps());

File.WriteAllBytes("danfse.pdf", pdf);
```

A biblioteca já inclui as fontes necessárias internamente. O logotipo é opcional.

---

### Configurando opções

```csharp
var deps = new DanfseDeps
{
    LogoPng = File.ReadAllBytes("logo.png"), // opcional

    Cancelada = true,
    isSubstituida = true, // ignorado se Cancelada também for true

    Auditoria = false,
    DestacarRet = false
};

byte[] pdf = DanfseGenerator.Gerar(xml, deps);
```

| Propriedade | Descrição |
| --- | --- |
| --- | --- |
| `LogoPng` | Logo exibida no DANFSe (opcional) |
| `Cancelada` | Exibe a marca d'água **CANCELADA** |
| `isSubstituida` | Exibe a marca d'água **SUBSTITUÍDA** |
| `Auditoria` | Exibe a tag XML correspondente a cada campo |
| `DestacarRet` | Destaca os campos de retenção em amarelo |
| `Divergencias` | Faixas **vermelhas** com a mensagem e campos marcados em vermelho |
| `Atencoes` | Faixas **amarelas** com a mensagem e campos marcados em amarelo |

---

### Divergências e atenções

Para conferência, é possível informar divergências e pontos de atenção. Cada um vira uma
listra horizontal com a mensagem, empilhada no espaço em branco do rodapé (acima do canhoto)
da última página, e os campos informados recebem fundo e borda da mesma cor, com um selo
(`D1`, `D2`… / `A1`, `A2`…) que liga o campo à listra. A listra começa com `DIVERGÊNCIA:` (vermelho)
ou `ANALISAR:` (amarelo). Mensagens longas quebram em até 3 linhas.
Em cima do grupo de listras sai uma aba cinza com `DanfseDeps.RotuloMarcacoes` (por padrão, o aviso de que a
auditoria foi gerada pelo JaguarDFe e não é informação do Portal Nacional); deixe vazio para não exibir a aba.

```csharp
var deps = new DanfseDeps
{
    Divergencias =
    {
        new DanfseMarcacao("Valor líquido difere do pedido (esperado R$ 980,00)",
                           DanfseCampo.ValorLiquido, DanfseCampo.ValorServico),
    },
    Atencoes =
    {
        new DanfseMarcacao("Alíquota de ISS acima da média", DanfseCampo.AliquotaIssqn),
        new DanfseMarcacao("Conferir contrato"), // só a listra, sem campo marcado
    },
};
```

- Os campos disponíveis estão no enum `DanfseCampo`.
- Um campo com divergência e atenção ao mesmo tempo fica vermelho e exibe os dois selos.
- Se o bloco do campo estiver suprimido (ex.: *INTERMEDIÁRIO NÃO IDENTIFICADO*), a linha do bloco é destacada.
- `InformacoesComplementares` marca o quadro inteiro.

---

## Observações

- As fontes necessárias já acompanham a biblioteca, não sendo necessário fornecê-las manualmente.
- O logotipo é opcional.

