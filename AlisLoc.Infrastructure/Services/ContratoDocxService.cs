using System.Globalization;
using AlisLoc.Domain.Entities;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AlisLoc.Infrastructure.Services;

public class ContratoDocxService
{
    private static readonly CultureInfo PtBr = new("pt-BR");

    public byte[] GerarContratoDocx(Contrato contrato)
    {
        using var stream = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            var locador = contrato.Imovel?.Locador;
            var imovel = contrato.Imovel;
            var locatario = contrato.Locatario;

            // Padrões de proprietária (Jandira Lini Schneider) e responsável pela assinatura (Nadiele Schneider)
            string nomeProprietaria = TextoOuPadrao(locador?.Nome, "Jandira Lini Schneider");
            string cpfProprietaria = TextoOuPadrao(locador?.Cpf, "000.000.000-00");
            string rgProprietaria = TextoOuPadrao(locador?.Rg, "não informado");
            string nacProprietaria = TextoOuPadrao(locador?.Nacionalidade, "brasileira");
            string ecProprietaria = TextoOuPadrao(locador?.EstadoCivil, "viúva");
            string profProprietaria = TextoOuPadrao(locador?.Profissao, "aposentada");
            string endProprietaria = TextoOuPadrao(
                locador?.Endereco,
                "Rua Guilherme Lugisland, 60, Bairro Flor da Serra (segundo andar), Joaçaba/SC");

            string nomeResponsavel = "Nadiele Schneider";
            string endResponsavel = "Rua Guilherme Lugisland, 60, Bairro Flor da Serra (segundo andar), Joaçaba/SC";

            string pixLocador = TextoOuPadrao(locador?.ChavePix, "a combinar");
            string titularPix = TextoOuPadrao(locador?.TitularConta, nomeProprietaria);

            string nomeLocatario = TextoOuPadrao(locatario?.Nome, "LOCATÁRIO NÃO INFORMADO");
            string nacLocatario = TextoOuPadrao(locatario?.Nacionalidade, "brasileiro(a)");
            string ecLocatario = TextoOuPadrao(locatario?.EstadoCivil, "estado civil não informado");
            string profLocatario = TextoOuPadrao(locatario?.Profissao, "profissão não informada");
            string rgLocatario = TextoOuPadrao(locatario?.Rg, "não informado");
            string cpfLocatario = TextoOuPadrao(locatario?.Cpf, "não informado");
            string whatsLocatario = TextoOuPadrao(locatario?.WhatsApp, "não informado");
            string emailLocatario = TextoOuPadrao(locatario?.Email, "não informado");

            string endImovel = TextoOuPadrao(imovel?.EnderecoCompleto, "Rua Guilherme Lugisland, nº 60, Bairro Flor da Serra");
            string cidadeImovel = TextoOuPadrao(imovel?.Cidade, "Joaçaba");
            string ufImovel = TextoOuPadrao(imovel?.Uf, "SC");
            string tipoImovel = TextoOuPadrao(imovel?.Tipo, "APARTAMENTO");
            string apelidoImovel = TextoOuPadrao(imovel?.Apelido, tipoImovel);
            string corPintura = TextoOuPadrao(imovel?.CorPinturaPadrao, "Papel Picado");
            string acabamentoTinta = TextoOuPadrao(imovel?.AcabamentoTinta, "SUVINIL semi-brilho");

            string valorAluguelFmt = contrato.ValorAluguel.ToString("C2", PtBr);
            string valorCaucaoFmt = contrato.ValorCaucao.ToString("C2", PtBr);
            string multaFmt = contrato.PercentualMultaAtraso.ToString("N2", PtBr);
            string jurosFmt = contrato.PercentualJurosMensal.ToString("N2", PtBr);
            string indiceFmt = TextoOuPadrao(contrato.IndiceReajuste, "IGP-M");

            // TÍTULO E QUALIFICAÇÃO
            body.AppendChild(CriarParagrafo(
                $"CONTRATO DE LOCAÇÃO DE {tipoImovel.ToUpper()} Nº {contrato.Id}",
                negrito: true,
                tamanho: "28",
                alinhamento: JustificationValues.Center,
                espacoDepois: "200"));

            body.AppendChild(CriarParagrafo(
                $"PROPRIETÁRIA / LOCADORA: {nomeProprietaria}, {nacProprietaria}, {ecProprietaria}, {profProprietaria}, portadora do RG nº {rgProprietaria} e inscrita no CPF sob o nº {cpfProprietaria}, residente e domiciliada em {endProprietaria}, chave PIX {pixLocador} (Titular: {titularPix}), neste ato representada, gerida e assinada por {nomeResponsavel}, residente em {endResponsavel}, na qualidade de administradora e representante autorizada da proprietária para celebrar, gerir e assinar o presente contrato.",
                espacoDepois: "120"));

            body.AppendChild(CriarParagrafo(
                $"LOCATÁRIO(A): {nomeLocatario}, {nacLocatario}, {ecLocatario}, {profLocatario}, portador(a) do RG nº {rgLocatario} e inscrito(a) no CPF sob o nº {cpfLocatario}, com WhatsApp nº {whatsLocatario} e e-mail {emailLocatario}.",
                espacoDepois: "120"));

            body.AppendChild(CriarParagrafo(
                $"As partes acima identificadas têm, entre si, justo e acertado o presente contrato de locação referente ao imóvel sito à {endImovel}, em {cidadeImovel} - {ufImovel} ({apelidoImovel}), consistente em {tipoImovel}, de propriedade de {nomeProprietaria}, regido pela Lei nº 8.245/1991 e pelas cláusulas seguintes:",
                espacoDepois: "160"));

            // CLÁUSULA I
            body.AppendChild(CriarTituloClausula("CLÁUSULA I – DO PRAZO E DA RESTITUIÇÃO"));
            body.AppendChild(CriarParagrafo(
                $"A locação vigorará pelo prazo de {contrato.PrazoMeses} ({contrato.PrazoMeses}) meses, com início em {contrato.DataInicio:dd/MM/yyyy} e término em {contrato.DataFim:dd/MM/yyyy}, devendo a parte locatária restituí-lo findo o prazo, independentemente de notificação judicial ou extrajudicial. Caso haja interesse de renovação, deverá haver novo acordo expresso entre as partes.",
                espacoDepois: "140"));

            // CLÁUSULA II
            body.AppendChild(CriarTituloClausula("CLÁUSULA II – DO VALOR DO ALUGUEL, REAJUSTE E VENCIMENTO"));
            body.AppendChild(CriarParagrafo(
                $"O valor mensal da locação fica estipulado em {valorAluguelFmt}, com reajuste anual usando por base de cálculo o {indiceFmt} do período (ou, na hipótese de extinção ou distorção do índice, o IPCA ou índice oficial substitutivo, sem redução do valor vigente). A data estabelecida para pagamento dos aluguéis será até o dia {contrato.DiaVencimento} de cada mês, mediante pagamento via PIX para a chave {pixLocador} (Titular: {titularPix}), servindo o comprovante como recibo.",
                espacoDepois: "140"));

            // CLÁUSULA III
            body.AppendChild(CriarTituloClausula("CLÁUSULA III – DA EXIGIBILIDADE, MORA E NÃO NOVAÇÃO"));
            body.AppendChild(CriarParagrafo(
                $"O aluguel será exigível impreterivelmente no dia do vencimento supra estabelecido. O pagamento após o prazo de vencimento implica em multa de mora de {multaFmt}% sobre o débito, acrescido de juros de {jurosFmt}% ao mês (calculados pro rata die) e correção monetária até a efetiva quitação."));
            body.AppendChild(CriarParagrafo(
                "Parágrafo único – A eventual tolerância em qualquer atraso ou demora no pagamento de aluguéis, impostos, taxas ou demais encargos de responsabilidade da parte locatária, em hipótese alguma poderá ser considerada como novação, renúncia ou modificação das condições do contrato, que permanecerão em vigor para todos os efeitos.",
                espacoDepois: "140"));

            // CLÁUSULA IV
            body.AppendChild(CriarTituloClausula("CLÁUSULA IV – DOS ENCARGOS, HIGIENE E VISTORIAS"));
            body.AppendChild(CriarParagrafo(
                "Além do aluguel são encargos da parte locatária o imposto predial (IPTU) proporcional, a taxa de luz, força, saneamento, esgoto, condomínio ordinário (quando houver) e quaisquer outras taxas ou tributos que recaiam ou venham a recair sobre o imóvel locado, que serão pagos às repartições arrecadadoras respectivas, devendo transferir a titularidade das contas de consumo no prazo de até 10 (dez) dias da assinatura."));
            body.AppendChild(CriarParagrafo(
                "Incumbe à parte locatária satisfazer por sua conta as exigências das autoridades sanitárias de higiene, bem como manter a limpeza e conservação do imóvel."));
            body.AppendChild(CriarParagrafo(
                "Parágrafo único – A parte locadora ou sua representante/administradora, por si ou por preposto, poderá vistoriar o imóvel durante a locação, mediante aviso prévio, para verificar o exato cumprimento das cláusulas deste contrato.",
                espacoDepois: "140"));

            // CLÁUSULA V
            body.AppendChild(CriarTituloClausula("CLÁUSULA V – DA INFRAÇÃO E DA RESCISÃO ANTECIPADA"));
            body.AppendChild(CriarParagrafo(
                "A infração de qualquer das cláusulas deste contrato faz incorrer o infrator na multa de 03 (três) aluguéis vigentes à época da infração, independente da época em que ocorrer, podendo importar na sua rescisão de pleno direito, sujeitando-se a parte inadimplente ao pagamento das perdas e danos que forem apurados."));
            body.AppendChild(CriarParagrafo(
                "Parágrafo único – Em caso de rescisão antecipada, a multa correspondente a 03 (três) aluguéis vigentes será apurada de forma proporcional ao período restante do contrato, nos termos do art. 4º da Lei nº 8.245/1991, sem prejuízo dos valores vencidos e eventuais danos apurados.",
                espacoDepois: "140"));

            // CLÁUSULA VI
            body.AppendChild(CriarTituloClausula("CLÁUSULA VI – DAS OBRAS, BENFEITORIAS, CONSERVAÇÃO E ENTREGA DAS CHAVES"));
            body.AppendChild(CriarParagrafo(
                "Nenhuma obra ou modificação será feita no imóvel sem autorização prévia e escrita da parte locadora ou de sua representante. Qualquer benfeitoria porventura construída adere ao imóvel, renunciando a parte locatária expressamente ao direito de retenção ou indenização, salvo se convier à parte locadora que tudo seja reposto ao estado anterior."));
            body.AppendChild(CriarParagrafo(
                "Parágrafo primeiro – Itens agregados ao imóvel oriundos de paredes, janelas, portas, fechaduras, torneiras, parte pluvial, hidráulica e elétrica, incluindo chuveiros, tomadas e demais itens que integram o imóvel devem permanecer em bom estado de uso e conservação, bem como funcionando como lhes foi entregue."));
            body.AppendChild(CriarParagrafo(
                "Parágrafo segundo – A responsabilidade da parte locatária pelo aluguel e demais obrigações legais e contratuais só terminará com a devolução definitiva das chaves, formalização de vistoria de saída e quitação dos débitos e reparos apurados.",
                espacoDepois: "140"));

            // CLÁUSULA VII
            body.AppendChild(CriarTituloClausula("CLÁUSULA VII – DA VISTORIA E PINTURA PADRÃO"));
            body.AppendChild(CriarParagrafo(
                "Após a rescisão contratual (caso ela ocorra por qualquer motivo), o imóvel deverá ser entregue em pleno estado de conservação, bem como devidamente pintado. O imóvel é entregue com pintura nova, devendo ser devolvido com pintura nova, na mesma cor e sem furos, manchas ou danos."));
            body.AppendChild(CriarParagrafo(
                $"A parte locadora ou sua representante fará vistoria para análise do estado do imóvel e da pintura (com registro objetivo de medições, cômodos e fotos quando aplicável). Caso seja necessária nova pintura ou reparos fora do desgaste natural do uso, a parte locatária deverá arcar com o valor das latas de tinta na cor \"{corPintura}\", marca {acabamentoTinta} (ou equivalente de mesma qualidade), o valor da mão de obra necessária e demais reparos de manutenção que se fizerem necessários.",
                espacoDepois: "140"));

            // CLÁUSULA VIII
            body.AppendChild(CriarTituloClausula("CLÁUSULA VIII – DA DESTINAÇÃO DO IMÓVEL"));
            body.AppendChild(CriarParagrafo(
                "O imóvel destina-se exclusivamente para fins residenciais, sendo vedado qualquer uso comercial, profissional ou diverso sem autorização expressa e escrita.",
                espacoDepois: "140"));

            // CLÁUSULA IX
            body.AppendChild(CriarTituloClausula("CLÁUSULA IX – DA SUBLOCAÇÃO, CESSÃO OU EMPRÉSTIMO"));
            body.AppendChild(CriarParagrafo(
                "Fica expressamente proibida a sublocação, cessão, transferência ou empréstimo do imóvel, total ou parcial, sem autorização prévia e por escrito da parte locadora ou de sua representante.",
                espacoDepois: "140"));

            // CLÁUSULA X
            body.AppendChild(CriarTituloClausula("CLÁUSULA X – DA BOA CONVIVÊNCIA E CONDOMÍNIO"));
            body.AppendChild(CriarParagrafo(
                "A parte locatária compromete-se a respeitar as normas de boa convivência, regimento interno e convenção, sendo responsável por multas decorrentes de infrações praticadas por si, familiares, prepostos ou visitantes, bem como por danos causados a vizinhos ou às áreas comuns.",
                espacoDepois: "140"));

            // CLÁUSULA XI
            body.AppendChild(CriarTituloClausula("CLÁUSULA XI – DA QUITAÇÃO DE CONTAS PARA DEVOLUÇÃO DAS CHAVES"));
            body.AppendChild(CriarParagrafo(
                "A devolução definitiva das chaves será formalizada mediante assinatura de termo de vistoria e apresentação das últimas contas de água e energia elétrica devidamente quitadas, sem prejuízo da cobrança posterior de eventuais diferenças apuradas ou danos verificados.",
                espacoDepois: "140"));

            // CLÁUSULA XII
            body.AppendChild(CriarTituloClausula("CLÁUSULA XII – DA GARANTIA LOCATÍCIA"));
            body.AppendChild(CriarParagrafo(
                $"Nos termos dos arts. 37 e 38 da Lei nº 8.245/1991, fica ajustada uma única modalidade de garantia locatícia neste contrato, consistente em {contrato.TipoGarantia}, no valor de {valorCaucaoFmt} (limitado a até 03 meses de aluguel), depositada em conta indicada pela parte locadora ou sua representante, para cobertura de eventuais inadimplementos, encargos, multas ou reparos, restituída ao final após quitação e vistoria, sem prejuízo da cobrança do saldo remanescente caso insuficiente.",
                espacoDepois: "140"));

            // CLÁUSULA XIII
            body.AppendChild(CriarTituloClausula("CLÁUSULA XIII – DAS COMUNICAÇÕES VIA WHATSAPP E E-MAIL"));
            body.AppendChild(CriarParagrafo(
                $"As partes reconhecem a validade das comunicações, cobranças, avisos e notificações enviadas por meio do WhatsApp ({whatsLocatario}) e do e-mail ({emailLocatario}) informados neste instrumento, comprometendo-se a manter seus canais de contato ativos e atualizados.",
                espacoDepois: "140"));

            // CLÁUSULA XIV
            body.AppendChild(CriarTituloClausula("CLÁUSULA XIV – DO TÍTULO EXECUTIVO EXTRAJUDICIAL E DO FORO"));
            body.AppendChild(CriarParagrafo(
                $"O presente contrato constitui título executivo extrajudicial nos termos do art. 784, inciso III, do Código de Processo Civil, assinado por duas testemunhas, elegendo as partes o Foro da Comarca de {cidadeImovel} - {ufImovel} para dirimir quaisquer questões oriundas deste instrumento, com renúncia a qualquer outro, por mais privilegiado que seja.",
                espacoDepois: "180"));

            // CRONOGRAMA DE PARCELAS
            body.AppendChild(CriarTituloClausula("CRONOGRAMA DE PARCELAS"));
            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 6 },
                    new BottomBorder { Val = BorderValues.Single, Size = 6 },
                    new LeftBorder { Val = BorderValues.Single, Size = 6 },
                    new RightBorder { Val = BorderValues.Single, Size = 6 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                ),
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct }
            ));

            var headerRow = new TableRow();
            headerRow.Append(
                CriarCelula("Parcela", negrito: true),
                CriarCelula("Vencimento", negrito: true),
                CriarCelula("Valor", negrito: true),
                CriarCelula("Situação", negrito: true)
            );
            table.AppendChild(headerRow);

            foreach (var p in contrato.Parcelas.OrderBy(x => x.NumeroParcela))
            {
                var row = new TableRow();
                row.Append(
                    CriarCelula(p.NumeroParcela.ToString()),
                    CriarCelula(p.DataVencimento.ToString("dd/MM/yyyy")),
                    CriarCelula(p.ValorOriginal.ToString("C2", PtBr)),
                    CriarCelula(p.Paga ? "Pago" : "Pendente")
                );
                table.AppendChild(row);
            }
            body.AppendChild(table);

            // ANEXO I - TERMO DE VISTORIA E REGISTRO OBJETIVO
            body.AppendChild(CriarParagrafo("", espacoDepois: "180"));
            body.AppendChild(CriarTituloClausula("ANEXO I – TERMO DE VISTORIA INICIAL E REGISTRO OBJETIVO"));
            body.AppendChild(CriarParagrafo($"• Proprietária do imóvel: {nomeProprietaria} (CPF: {cpfProprietaria})."));
            body.AppendChild(CriarParagrafo($"• Pintura padrão do imóvel: Cor \"{corPintura}\" – Acabamento/Marca: {acabamentoTinta}."));
            body.AppendChild(CriarParagrafo($"• Leitura inicial de energia elétrica (Luz): {TextoOuPadrao(contrato.LeituraLuzInicial, "___________________________")}."));
            body.AppendChild(CriarParagrafo($"• Leitura inicial de água/hidrômetro: {TextoOuPadrao(contrato.LeituraAguaInicial, "___________________________")}."));
            body.AppendChild(CriarParagrafo($"• Quantidade de chaves entregues: {contrato.QuantidadeChaves} unidade(s)."));
            body.AppendChild(CriarParagrafo($"• Registro objetivo (cômodos, medições e fotos anexas): {TextoOuPadrao(contrato.ObservacoesVistoria, "Imóvel entregue limpo, pintado e com registro fotográfico e de medições conferido pelas partes.")}", espacoDepois: "200"));

            // ENCERRAMENTO E ASSINATURAS COM 2 TESTEMUNHAS
            body.AppendChild(CriarParagrafo(
                $"E, por estarem justos e contratados, {nomeResponsavel} (na qualidade de administradora/representante autorizada da proprietária {nomeProprietaria}) e a parte locatária lavram o presente instrumento em 02 (duas) vias de igual teor e forma, juntamente com 02 (duas) testemunhas, para as finalidades de direito.",
                espacoDepois: "140"));

            body.AppendChild(CriarParagrafo(
                $"({cidadeImovel}, {DateTime.Now:dd 'de' MMMM 'de' yyyy}).",
                alinhamento: JustificationValues.Right,
                espacoDepois: "260"));

            body.AppendChild(CriarParagrafo(
                "______________________________          ______________________________",
                alinhamento: JustificationValues.Center,
                espacoDepois: "40"));

            body.AppendChild(CriarParagrafo(
                $"{nomeResponsavel.ToUpper()}                         {nomeLocatario.ToUpper()}",
                negrito: true,
                alinhamento: JustificationValues.Center,
                espacoDepois: "20"));

            body.AppendChild(CriarParagrafo(
                $"Rep. da Proprietária ({nomeProprietaria})          LOCATÁRIO(A)",
                alinhamento: JustificationValues.Center,
                espacoDepois: "260"));

            body.AppendChild(CriarParagrafo(
                "______________________________          ______________________________",
                alinhamento: JustificationValues.Center,
                espacoDepois: "40"));

            body.AppendChild(CriarParagrafo(
                "TESTEMUNHA 1                                            TESTEMUNHA 2",
                negrito: true,
                alinhamento: JustificationValues.Center,
                espacoDepois: "20"));

            body.AppendChild(CriarParagrafo(
                "Nome / CPF: _________________            Nome / CPF: _________________",
                alinhamento: JustificationValues.Center));

            mainPart.Document.Save();
        }

        return stream.ToArray();
    }

    private static string TextoOuPadrao(string? valor, string padrao) =>
        string.IsNullOrWhiteSpace(valor) ? padrao : valor.Trim();

    private static Paragraph CriarTituloClausula(string texto) =>
        CriarParagrafo(texto, negrito: true, tamanho: "22", espacoAntes: "160", espacoDepois: "80");

    private static Paragraph CriarParagrafo(
        string texto,
        bool negrito = false,
        string tamanho = "21",
        JustificationValues? alinhamento = null,
        string espacoAntes = "0",
        string espacoDepois = "80")
    {
        var pPr = new ParagraphProperties(
            new SpacingBetweenLines { Before = espacoAntes, After = espacoDepois, Line = "276", LineRule = LineSpacingRuleValues.Auto }
        );
        if (alinhamento.HasValue)
            pPr.Append(new Justification { Val = alinhamento.Value });

        var rPr = new RunProperties(
            new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri" },
            new FontSize { Val = tamanho }
        );
        if (negrito)
            rPr.Append(new Bold());

        return new Paragraph(pPr, new Run(rPr, new Text(texto) { Space = SpaceProcessingModeValues.Preserve }));
    }

    private static TableCell CriarCelula(string texto, bool negrito = false)
    {
        return new TableCell(
            new TableCellProperties(new TableCellMargin(
                new TopMargin { Width = "80", Type = TableWidthUnitValues.Dxa },
                new BottomMargin { Width = "80", Type = TableWidthUnitValues.Dxa },
                new LeftMargin { Width = "120", Type = TableWidthUnitValues.Dxa },
                new RightMargin { Width = "120", Type = TableWidthUnitValues.Dxa }
            )),
            CriarParagrafo(texto, negrito: negrito, tamanho: "20", espacoDepois: "0")
        );
    }
}