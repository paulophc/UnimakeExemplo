Imports System.IO
Imports System.Xml
Imports System.Security.Cryptography.X509Certificates
Imports Unimake.Business.DFe.Xml.NFe

Public Class MPNSabra
	Dim first = True

#Region " ...MPNSabra_Load, MPNSabra_Shown - Efetua funções de inicialização... "

	Private Sub MPNSabra_Load(sender As Object, e As EventArgs) Handles MyBase.Load

	End Sub

	Private Sub MPNSabra_Shown(sender As Object, e As EventArgs) Handles Me.Shown
		If first Then
			first = False

			Le_Arquivo_Ini("mpnsabra.ini")

			LocalPFXTextBox.Text = LocalPFX
			SenhaPFXTextBox.Text = SenhaPFX
			Seleciona_Certificados_Instalados_WindowsCheckBox.Checked = String.IsNullOrWhiteSpace(LocalPFX)

			' Inicializa a Configuração
			Configurar()

			Dim ok = True

			If Seleciona_Certificados_Instalados_WindowsCheckBox.Checked Then
				ok = Seleciona_Certificados_Instalados_Windows()
			Else 'Lê Certificado em arquivo .PFX
				ok = Certificado_Valido()
			End If

			certificado_ja_validado = ok
		End If
	End Sub

#End Region

#Region ".... Botões de Ação ...."

	Private Sub Estado_ServicoButton_Click(sender As Object, e As EventArgs) Handles Estado_ServicoButton.Click
		EstadoServicoNFe()
	End Sub

	Private Sub Inutilização_Click(sender As Object, e As EventArgs) Handles InutilizaçãoButton.Click
		InutilizarNumero()
	End Sub

	Private Sub CancelarNFeButton_Click(sender As Object, e As EventArgs) Handles CancelarNFeButton.Click
		CancelarNFe()
	End Sub

	Private Sub ConsultarSituacaoNFeButton_Click(sender As Object, e As EventArgs) Handles ConsultarSituacaoNFeButton.Click
		ConsultarSituacaoNF()
	End Sub

	Private Sub EnviarNFeButton_Click(sender As Object, e As EventArgs) Handles EnviarNFeButton.Click
		EnviarNFe()
	End Sub

	Private Sub EnviarXMLButton_Click(sender As Object, e As EventArgs) Handles EnviarXMLButton.Click
		AutorizarPorArquivoNFe()
	End Sub

	Private Sub EnviarCCeButton_Click(sender As Object, e As EventArgs) Handles EnviarCCeButton.Click
		EnviarEventoCCe()
	End Sub

	Private Sub EncerrarButton_Click(sender As Object, e As EventArgs) Handles EncerrarButton.Click
		End
	End Sub

#End Region

#Region " ... Estado do Serviço da NFe ... "
	''' <summary>
	''' Consulta o estado do serviço da NFe
	''' </summary>

	Public Sub EstadoServicoNFe()
		Dim ok = True

		If Seleciona_Certificados_Instalados_WindowsCheckBox.Checked = True Then
			ok = Seleciona_Certificados_Instalados_Windows()
		Else 'Lê Certificado em arquivo .PFX
			ok = Certificado_Valido()
		End If

		certificado_ja_validado = ok

		If ok Then
			Dim Xml = New ConsStatServ

			Xml.Versao = Versao
			Xml.CUF = cUF
			Xml.TpAmb = TpAmb
			' Xml.TpEmiss = "1"
			Xml.XServ = "STATUS"

			'Dim StatusServico
			If TipoNF = 55 Then
				Autorizacao = New Unimake.Business.DFe.Servicos.NFe.StatusServico(Xml, Configuracao)
			Else
				Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.StatusServico(Xml, Configuracao)
			End If

			If Executar_Autorizacao() Then
				Set_Logs("Retorno:")
				Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
				Set_Logs("Motivo: " & Autorizacao.result.cstat & " - " & Autorizacao.Result.XMotivo)
			Else
				Set_Logs("Sem Certificado Instalado", False)
			End If
		End If
	End Sub

#End Region

#Region " ... Inutilização de Números ... "

	Public Sub InutilizarNumero()
		'    * ---------------------------------------------------------------------------------
		'* Consumindo o serviço de inutilização de números da NFe
		'* ---------------------------------------------------------------------------------

		Dim InutNFe = New InutNFe
		Dim InutNFeInfInut = New InutNFeInfInut

		InutNFeInfInut.Ano = "22"
		InutNFeInfInut.CNPJ = Preencher(CNPJ, "14")
		InutNFeInfInut.CUF = cUF
		InutNFeInfInut.Mod = TipoNF
		InutNFeInfInut.NNFIni = Trim(NumInicialTextBox.Text)
		InutNFeInfInut.NNFFin = Trim(NumFinalTextBox.Text)
		InutNFeInfInut.Serie = Serie
		InutNFeInfInut.TpAmb = TpAmb
		InutNFeInfInut.XJust = "Justificativa da inutilizacao de teste"
		InutNFe.Versao = Versao

		InutNFe.InfInut = InutNFeInfInut

		'* Consumir o serviço

		'    Dim Inutilizacao
		If TipoNF = 55 Then
			Autorizacao = New Unimake.Business.DFe.Servicos.NFe.Inutilizacao(InutNFe, Configuracao)
		Else
			Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.Inutilizacao(InutNFe, Configuracao)
		End If

		If Executar_Autorizacao() Then
			Set_Logs("Retorno:")
			Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
			Set_Logs("Motivo: " & Autorizacao.result.InfInut.CStat & " - " & Autorizacao.result.InfInut.XMotivo)

			'* 102 Inutilizacao homologada

			If Autorizacao.result.InfInut.CStat = 102 Then
				Autorizacao.GravarXmlDistribuicao(di_retorno.FullName)
			Else
				' Erro na Inutilização
				Autorizacao.GravarXmlDistribuicao(di_erro.FullName)
			End If
		End If
	End Sub

#End Region

#Region " ... Cancelar a NFe ... "

	Public Sub CancelarNFe()
		Dim EnvEvento = New EnvEvento
		Dim Evento = New Evento
		Dim DetEventoCanc = New DetEventoCanc

		EnvEvento.Versao = "1.00"
		EnvEvento.IdLote = "000000000000001"

		Evento.Versao = "1.00"

		With DetEventoCanc
			.Versao = "1.00"
			.NProt = "141190000660363"
			.XJust = "Justificativa para cancelamento da NFe de teste"
			.DescEvento = "Cancelamento"
		End With

		Dim InfEvento = New InfEvento
		InfEvento.DetEvento = DetEventoCanc

		With InfEvento
			.COrgao = UFBrasil.SP
			.ChNFe = Trim(ChaveNFeTextBox.Text)
			.CNPJ = Preencher(CNPJ, "14")
			.DhEvento = Now
			.TpEvento = TipoEventoMDFe.Cancelamento ' 110111
			.NSeqEvento = 1
			.VerEvento = "1.00"
			.TpAmb = TpAmb
		End With

		Evento.InfEvento = InfEvento

		EnvEvento.Evento.Add(Evento)

		Try
			'       Dim RecepcaoEvento
			If TipoNF = 55 Then
				Autorizacao = New Unimake.Business.DFe.Servicos.NFe.RecepcaoEvento(EnvEvento, Configuracao)
			Else
				Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.RecepcaoEvento(EnvEvento, Configuracao)
			End If

			If Executar_Autorizacao() Then
				Set_Logs("Retorno:")
				Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
				Set_Logs("Motivo: " & Autorizacao.Result.RetEvento(0).InfEvento.CStat & " - " & Autorizacao.Result.RetEvento(0).InfEvento.XMotivo)

				'  Gravar o XML de distribuição se a inutilização foi homologada
				If Autorizacao.result.CStat = 128 Then ''128 = Lote de evento processado com sucesso
					Dim CStatr As String = Autorizacao.Result.RetEvento(0).InfEvento.CStat
					'' 135: Evento homologado com vinculação da respectiva NFe
					'' 136: Evento homologado sem vinculação com a respectiva NFe (SEFAZ não encontrou a NFe na base dela)
					'' 155: Evento de Cancelamento homologado fora do prazo permitido para cancelamento

					If CStatr = 135 Or CStatr = 136 Or CStatr = 155 Then
						Autorizacao.GravarXmlDistribuicao(di_retorno.FullName)
					Else ''Evento rejeitado
						Autorizacao.GravarXmlDistribuicao(di_erro.FullName)
					End If
				Else
					Set_Logs("Lote não processado. Stat = " & Autorizacao.result.CStat, False)
				End If
			End If
		Catch ex As Exception
			Set_Logs("Erro no Cancelamento da NFe." & vbCrLf & ex.Message, False)
		End Try
	End Sub

#End Region

#Region " ... Consultar Situação da NFe ... "

	Public Sub ConsultarSituacaoNF()
		Dim Xml = New ConsSitNFe

		Xml.Versao = Versao
		Xml.TpAmb = TpAmb
		Xml.ChNFe = Trim(ChaveNFeTextBox.Text)

		'  Dim ConsultaProtocolo
		If TipoNF = 55 Then
			Autorizacao = New Unimake.Business.DFe.Servicos.NFe.ConsultaProtocolo(Xml, Configuracao)
		Else
			Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.ConsultaProtocolo(Xml, Configuracao)
		End If

		If Executar_Autorizacao() Then
			Set_Logs("Retorno:")
			Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
			Set_Logs("Motivo: " & Autorizacao.result.cstat & " - " & Autorizacao.Result.XMotivo)
		End If
	End Sub

#End Region

#Region " ... Enviar Evento Carta de Correção ... "

	Public Sub EnviarEventoCCe()
		Dim EnvEvento = New EnvEvento
		EnvEvento.Versao = "1.00"
		EnvEvento.IdLote = "000000000000001"

		Dim Evento = New Evento
		Evento.Versao = "1.00"

		Dim DetEventoCanc = New DetEventoCCE

		With DetEventoCanc
			.Versao = "1.00"
			.XCorrecao = "CFOP errada, segue CFOP correta."
		End With

		Dim InfEvento = New InfEvento
		InfEvento.DetEvento = DetEventoCanc

		With InfEvento
			.COrgao = UFBrasil.SP
			.ChNFe = Trim(ChaveNFeTextBox.Text)
			.CNPJ = Preencher(CNPJ, "14")
			.DhEvento = Now
			.TpEvento = TipoEventoMDFe.CartaCorrecao ' 110110 
			.NSeqEvento = 1
			.VerEvento = "1.00"
			.TpAmb = TpAmb
		End With

		Evento.InfEvento = InfEvento
		EnvEvento.Evento.Add(Evento)

		'      Dim RecepcaoEvento
		If TipoNF = 55 Then
			Autorizacao = New Unimake.Business.DFe.Servicos.NFe.RecepcaoEvento(EnvEvento, Configuracao)
		Else
			Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.RecepcaoEvento(EnvEvento, Configuracao)
		End If

		If Executar_Autorizacao() Then
			Set_Logs("Retorno:")
			Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
			Set_Logs("Motivo: " & Autorizacao.Result.RetEvento(0).InfEvento.CStat & " - " & Autorizacao.Result.RetEvento(0).InfEvento.XMotivo)

			'  Gravar o XML de distribuição se a carta de correção foi homologada
			If Autorizacao.result.CStat = 128 Then ''128 = Lote de evento processado com sucesso
				Dim CStatr As String = Autorizacao.Result.RetEvento(0).InfEvento.CStat

				'' 134: Evento homologado
				'' 135: Evento homologado com vinculação da respectiva NFe
				'' 136: Evento homologado sem vinculação com a respectiva NFe (SEFAZ não encontrou a NFe na base dela)
				'' 155: Evento de Cancelamento homologado fora do prazo permitido para cancelamento

				If CStatr = 134 Or CStatr = 135 Or CStatr = 136 Or CStatr = 155 Then
					Autorizacao.GravarXmlDistribuicao(di_retorno.FullName)
				Else ''Evento rejeitado
					Autorizacao.GravarXmlDistribuicao(di_erro.FullName)
				End If
			Else
				Set_Logs("Lote não processado. Stat = " & Autorizacao.result.CStat, False)
			End If
		End If
	End Sub

#End Region

#Region " ... Enviar NFe por Arquivo XML ... "
	''' <summary>
	''' Envia NFe usando o .xml previamente gerado.
	''' </summary>
	Public Sub EnviarNFe()
		Dim ok = True
		Dim fi = New FileInfo(LocalXMLTextBox.Text)

		If fi.Exists Then
			Configurar()

			Dim Xml = New EnviNFe
			Dim NFe = New NFe
			Dim InfNFe = New InfNFe
			Dim Doc = New XmlDocument

			Doc.Load(fi.FullName)

			With Xml
				.IdLote = "000000000000021"
				.IndSinc = SimNao.Sim
				.Versao = "4.00"
			End With

			Xml.NFe = New List(Of NFe)

			Try
				Xml.NFe.Add(Unimake.Business.DFe.Utility.XMLUtility.Deserializar(Of NFe)(Doc))
			Catch ex As Exception
				Set_Logs("Falha detectada ao deserializar o xml" & vbCrLf & ex.Message, False)
				ok = False
			End Try

			If ok Then
				Try
					'           Dim Autorizacao
					If TipoNF = 55 Then
						Autorizacao = New Unimake.Business.DFe.Servicos.NFe.Autorizacao(Xml, Configuracao)
					Else
						Configuracao.CSCIdToken = "000002"
						Configuracao.CSC = "700AF32597135C031195D7160554ECF5TJGI"
						Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.Autorizacao(Xml, Configuracao)
					End If

					If Executar_Autorizacao() Then
						Set_Logs("Retorno:")
						Set_Logs(FormatarXmlLegivel(Autorizacao.RetornoWSString))
						Set_Logs("Motivo: " & Autorizacao.Result.Cstat & " - " & Autorizacao.Result.XMotivo)

						Dim cStat = Autorizacao.Result.ProtNFe.InfProt.CStat

						If cStat = 100 OrElse '//Autorizado o uso da NFe
							cStat = 110 OrElse '//Uso Denegado
							cStat = 150 OrElse '//Autorizado o uso da NF-e, autorização fora de prazo
							cStat = 205 OrElse '//NF-e está denegada na base de dados da SEFAZ [nRec:999999999999999]
							cStat = 301 OrElse '//Uso Denegado: Irregularidade fiscal do emitente
							cStat = 302 OrElse '//Uso Denegado: Irregularidade fiscal do destinatário
							cStat = 303 Then   '//Uso Denegado: Destinatário não habilitado a operar na UF

							' gravar o arquivo autorizado
							Autorizacao.GravarXmlDistribuicao(di_retorno.FullName)

							' Gerar o Objeto para pegar a string e gravar em banco de dados
							Dim docProcNFe As XmlDocument
							docProcNFe = Autorizacao.NfeProcResult.GerarXML()

							'Mostra o nome do arquivo gerado
							Set_Logs(Autorizacao.NfeProcResult.NomeArquivoDistribuicao)
						Else
							Set_Logs("Nota Rejeitada: " & cStat & " - " & Autorizacao.Result.ProtNFe.InfProt.XMotivo, False)
						End If
					End If
				Catch ex As Exception
					Set_Logs("Autorizacao : " & ex.ToString)
				End Try
			End If
		Else
			Set_Logs("Arquivo: " & fi.FullName & " não encontrado", False)
		End If
	End Sub

#End Region

#Region " ... AutorizarPorArquivoNFe - Inicializa a NFe e envia ... "
	''' <summary>
	''' Inicializa a NFe e Envia.
	''' </summary>
	Public Sub AutorizarPorArquivoNFe()
		Dim Xml = New EnviNFe
		Dim NFe = New NFe
		Dim InfNFe = New InfNFe

		Dim det = New Det
		Dim prod = New Prod
		Dim ICMS = New ICMS
		Dim PIS = New PIS
		Dim PISOutr = New PISOutr
		Dim COFINS = New COFINS
		Dim COFINSOutr = New COFINSOutr
		Dim Imposto = New Imposto
		Dim Total = New Total
		Dim ICMSTot = New ICMSTot
		Dim Transp = New Transp
		Dim Vol = New Vol
		Dim Cobr = New Cobr
		Dim Fat = New Fat
		Dim Dup = New Dup
		Dim Pag = New Pag
		Dim DetPag = New DetPag
		Dim InfAdic = New InfAdic
		Dim InfRespTec = New InfRespTec
		Dim ICMSSN101 = New ICMSSN101

		With InfAdic
			.InfCpl = ";CONTROLE: 0000241197;PEDIDO(S) ATENDIDO(S): 300474;Empresa optante pelo simples nacional, conforme lei compl. 128 de 19/12/2008;Permite o aproveitamento do credito de ICMS no valor de R$ 2,40, correspondente ao percentual de 2,83% . Nos termos do Art. 23 - LC 123/2006 (Resolucoes CGSN n. 10/2007 e 53/2008);Voce pagou aproximadamente: R$ 6,69 trib. federais / R$ 5,94 trib. estaduais / R$ 0,00 trib. municipais. Fonte: IBPT/empresometro.com.br 18.2.B A3S28F;"
		End With

		With InfRespTec
			.CNPJ = "06117473000150"
			.XContato = "Wandrey Mundin Ferreira"
			.Email = "wandrey@unimake.com.br"
			.Fone = "04431414900"
		End With

		With Vol
			.QVol = 1
			.Esp = "Caixa"
			.Marca = ""
			.PesoL = 1.0
			.PesoB = 1.5
		End With

		With Transp
			.ModFrete = 9 'ModalidadeFrete.ContratacaoFretePorContaRemetente_CIF,
			.Vol = New List(Of Vol) From {Vol}
		End With

		With Fat
			.NFat = "057910"
			.VOrig = 169.8
			.VDesc = 0
			.VLiq = 169.8
		End With

		With Dup
			.NDup = "001"
			.DVenc = Now
			.VDup = 169.8
		End With

		With DetPag
			.IndPag = 0 'IndicadorPagamento.PagamentoVista
			.TPag = 10 'MeioPagamento.Dinheiro
			.VPag = 169.8
		End With

		With Pag
			.DetPag = New List(Of DetPag) From {DetPag}
		End With

		With Cobr
			.Fat = Fat
			.Dup = New List(Of Dup) From {Dup}
		End With

		With ICMSTot
			.VBC = 0
			.VICMS = 0
			.VICMSDeson = 0
			.VFCP = 0
			.VBCST = 0
			.VST = 0
			.VFCPST = 0
			.VFCPSTRet = 0
			.VProd = 169.8
			.VFrete = 0
			.VSeg = 0
			.VDesc = 0
			.VII = 0
			.VIPI = 0
			.VIPIDevol = 0
			.VPIS = 0
			.VCOFINS = 0
			.VOutro = 0
			.VNF = 169.8
			.VTotTrib = 25.26
		End With

		With Total
			.ICMSTot = ICMSTot
		End With

		With PISOutr
			.CST = "99"
			.VBC = 0.00
			.PPIS = 0.00
			.VPIS = 0.00
		End With

		With PIS
			.PISOutr = PISOutr
		End With

		With COFINSOutr
			.CST = "99"
			.VBC = 0.00
			.PCOFINS = 0.00
			.VCOFINS = 0.00
		End With

		With COFINS
			.COFINSOutr = COFINSOutr
		End With

		With ICMSSN101
			.Orig = 0 'OrigemMercadoria.Nacional
			.PCredSN = 2.8255
			.VCredICMSSN = 2.4
		End With

		With prod
			.CProd = "01042"
			.CEAN = "SEM GTIN"
			.XProd = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL"
			.NCM = "84714900"
			.CFOP = "6101"
			.UCom = "CX"
			.QCom = 1.0
			.VUnCom = 84.9
			.VProd = 84.9
			.CEANTrib = "SEM GTIN"
			.UTrib = "CX"
			.QTrib = 1.0
			.VUnTrib = 84.9
			.IndTot = 1 'SimNao.Sim
			.XPed = "300474"
			.NItemPed = 1
		End With


		With ICMS
			.ICMSSN101 = ICMSSN101
		End With

		With Imposto
			.VTotTrib = 12.63
			.ICMS = ICMS
			.PIS = PIS
			.COFINS = COFINS
		End With

		Dim Emit As New Emit
		Dim EnderEmit As New EnderEmit
		Dim Dest As New Dest
		Dim EnderDest As New EnderDest
		Dim Ide As New Ide

		With EnderDest
			.XLgr = "AVENIDA DA SAUDADE"
			.Nro = "1555"
			.XBairro = "CAMPOS ELISEOS"
			.CMun = 3543402
			.XMun = "RIBEIRAO PRETO"
			.UF = UFBrasil.SP
			.CEP = "14080000"
			.Fone = "01639611500"
		End With

		With Dest
			.CNPJ = "04218457000128"
			.XNome = "NF-E EMITIDA EM AMBIENTE DE HOMOLOGACAO - SEM VALOR FISCAL"
			.EnderDest = EnderDest
			.IndIEDest = 0 'IndicadorIEDestinatario.ContribuinteICMS
			.IE = "582614838110"
			.Email = "janelaorp@janelaorp.com.br"
		End With

		With EnderEmit
			.XLgr = "RUA ANTONIO FELIPE"
			.Nro = "1500"
			.XBairro = "CENTRO"
			.CMun = 4118402
			.XMun = "PARANAVAI"
			.UF = UFBrasil.PR
			.CEP = "87704030"
			.Fone = "04431414900"
		End With

		With Emit
			.CNPJ = "06117473000150"
			.XNome = "UNIMAKE SOLUCOES CORPORATIVAS LTDA"
			.XFant = "UNIMAKE - PARANAVAI"
			.EnderEmit = EnderEmit

			.IE = "9032000301"
			.IM = "14018"
			.CNAE = "6202300"
			.CRT = 1 'CRT.SimplesNacional
		End With

		With det
			.NItem = 1
			.Prod = prod
			.Imposto = Imposto
		End With

		With Ide
			.CNF = "1234567"
			.CUF = UFBrasil.PR
			.NatOp = "VENDA PRODUC.DO ESTABELEC"
			.Mod = ModeloDFe.NFe
			.Serie = 1
			.NNF = 57972
			.DhEmi = Now
			.DhSaiEnt = Now
			.TpNF = 1 'TipoOperacao.Saida
			.IdDest = 1 'DestinoOperacao.OperacaoInterestadual
			.CMunFG = 4118402
			.TpImp = 1 'FormatoImpressaoDANFE.NormalRetrato
			.TpEmis = TipoEmissao.Normal
			.TpAmb = TpAmb
			.FinNFe = 1 'FinalidadeNFe.Normal
			.IndFinal = 1 'SimNao.Sim
			.IndPres = IndicadorPresenca.OperacaoPresencial
			.ProcEmi = ProcessoEmissao.AplicativoContribuinte
			.VerProc = "TESTE 1.00"
		End With

		With InfNFe
			InfNFe.Versao = Versao
			InfNFe.Ide = Ide

			.Emit = Emit
			.Dest = Dest
			.Det = New List(Of Det) From {det}

			.Total = Total


			.Transp = Transp

			.Cobr = Cobr
			.Pag = Pag


			.InfAdic = InfAdic

			.InfRespTec = InfRespTec
		End With

		With NFe
			.InfNFe = New List(Of InfNFe) From {InfNFe}
		End With

		Xml.Versao = Versao
		Xml.IdLote = "000000000000001"
		Xml.IndSinc = 0

		Xml.NFe.Add(NFe)


		'Dim Autorizacao
		If TipoNF = 55 Then
			Autorizacao = New Unimake.Business.DFe.Servicos.NFe.Autorizacao(Xml, Configuracao)
		Else
			Autorizacao = New Unimake.Business.DFe.Servicos.NFCe.Autorizacao(Xml, Configuracao)
		End If

		Autorizacao.Executar()
		'
		'//Gravar o arquivo do conteúdo retornado em uma pasta qualquer para ter em segurança.
		'Pode-se também gravar na base de dados. Fica a critério de cada um.
		'My.Computer.FileSystem.WriteAllText(di_retorno.FullName &  "\nomearquivoretorno.xml", Autorizacao.RetornoWSString, False)

		If Autorizacao.Result.ProtNFe <> "" Then
			Dim ok = True

			Select Case Autorizacao.Result.ProtNFe.InfProt.CStat

				Case 100 'Autorizado o uso da NFe

				Case 110 'Uso Denegado

				Case 150 'Autorizado o uso da NF-e, autorização fora de prazo

				Case 205 'NF-e está denegada na base de dados da SEFAZ [nRec:999999999999999]

				Case 301 'Uso Denegado: Irregularidade fiscal do emitente

				Case 302 'Uso Denegado: Irregularidade fiscal do destinatário

				Case 303 'Uso Denegado: Destinatário não habilitado a operar na UF

				Case Else
					'NF Rejeitada
					'tratamentos diversos
					ok = False
			End Select

			If ok Then
				'Gravar o XML de distribuição se a nota foi autorizada ou denegada
				Autorizacao.GravarXmlDistribuicao(di_retorno.FullName)
				Dim docProcNFe As XmlDocument
				docProcNFe = Autorizacao.NfeProcResult.GerarXML()
				Set_Logs(Autorizacao.NfeProcResult.NomeArquivoDistribuicao)
			End If
		End If
	End Sub

#End Region

#Region " ... Seleciona_Certificados_Instalados_Windows ... "

	Public Function Seleciona_Certificados_Instalados_Windows() As Boolean
		Dim ok = True

		'Para Certificados Instalados , a senha não será testada.
		'Configuracao.CertificadoSenha = "xxxxxxxxxx"

		Configuracao.CertificadoArquivo = ""
		Configuracao.certificadoSenha = ""
		Configuracao.CertificadoDigital = SemCertificado

		Dim store As X509Store = New X509Store("MY", StoreLocation.CurrentUser)
		store.Open(OpenFlags.ReadOnly OrElse OpenFlags.OpenExistingOnly)

		Dim Collection As New X509Certificate2Collection(store.Certificates)
		' Seleciona os certificados dentro das datas de validade
		Dim Collection1 As New X509Certificate2Collection(Collection.Find(X509FindType.FindByTimeValid, Now, False))

		'Dim Collection2 As X509Certificate2Collection = New X509Certificate2Collection(Collection.Find(X509FindType.FindByKeyUsage, X509KeyUsageFlags.DigitalSignature, False))
		'Dim Collection3 As X509Certificate2Collection = New X509Certificate2Collection(Collection.Find(X509FindType.FindByIssuerName, "Masimo Ind e Com de Art De Vestuario Ltda", False))

		Dim sCollections As X509Certificate2Collection

		If certificado_ja_validado Then
			sCollections = X509Certificate2UI.SelectFromCollection(Collection1, "Certificado(s) Digital(is) disponível(is)", "Selecione o certificado digital para uso no aplicativo", X509SelectionFlag.SingleSelection)
		Else
			sCollections = Collection1
		End If

		If (sCollections.Count > 0) Then
			oX509Cert = sCollections(0)
			oCertificado = oX509Cert
			Configuracao.CertificadoDigital = oCertificado

			Set_Logs("Certificado instalado início: " & oCertificado.NotBefore.ToShortDateString & " término: " & oCertificado.NotAfter.ToShortDateString)

			'  Exibir dados do Certificado Selecionado
			Dim campo = String.Empty
			campo += "Data Inicial: " & oCertificado.NotBefore & " Data Final : " & oCertificado.NotAfter & Environment.NewLine
			campo += "Certificate Verified: " & oCertificado.Verify() & Environment.NewLine
			campo += "Simple Name: " & oCertificado.GetNameInfo(X509NameType.SimpleName, True) & Environment.NewLine
			campo += "Signature Algorithm: " & oCertificado.SignatureAlgorithm.FriendlyName & Environment.NewLine
			campo += "Public Key: " & oCertificado.GetRSAPublicKey.ToXmlString(False) & Environment.NewLine
			campo += "Certificate Archived: " & oCertificado.Archived & Environment.NewLine
			campo += "Length of Raw Data: " & oCertificado.RawData.Length & Environment.NewLine
			Set_Logs(campo)

			X509Certificate2UI.DisplayCertificate(oCertificado)

			store.Close()
		Else
			Dim msgResultado As String = "Nenhum certificado digital foi selecionado ou o certificado selecionado está com problemas."
			Set_Logs(msgResultado, False)
			ok = False
		End If

		Return ok
	End Function

#End Region

#Region " ... Certificado_Valido - Valida o Certificado pfx ... "

	Public Function Certificado_Valido() As Boolean
		Dim ok = True

		If Not String.IsNullOrWhiteSpace(LocalPFXTextBox.Text) AndAlso Not String.IsNullOrWhiteSpace(SenhaPFXTextBox.Text) Then
			Dim fi = New FileInfo(Trim(LocalPFXTextBox.Text))

			If fi.Exists Then
				Dim selCertificado = New Unimake.Security.Platform.CertificadoDigital
				Dim uCertificado = selCertificado.CarregarCertificadoDigitalA1(Trim(LocalPFXTextBox.Text), Trim(SenhaPFXTextBox.Text))

				If uCertificado.NotBefore > Now Then
					Set_Logs("Certificado não é válido.", False)
					ok = False
				End If

				If uCertificado.NotAfter < Now Then
					Set_Logs("Data de validade do certificado expirada.", False)
					ok = False
				End If

				If ok Then
					oCertificado = uCertificado
					Configuracao.CertificadoDigital = oCertificado

					Set_Logs("Certificado pfx Inicio: " & uCertificado.NotBefore.ToShortDateString & " Término: " & uCertificado.NotAfter)
				End If
			Else
				Set_Logs("Arquivo: " & fi.FullName & " não encontrado.", False)
				ok = False
			End If
		Else
			Set_Logs("Informe o local e senha do certificado pfx")
		End If

		Return ok
	End Function

#End Region

#Region " Set_Logs, Lista_Logs - Adiciona os parametros na lista de Logs, Lista em ListBox e grava no arquivo de logs "

	Public Sub Set_Logs(ByVal msg As String, Optional ok As Boolean = True)
		Dim slines = Split(msg, vbCrLf)

		For Each line In slines
			Lista_Logs(line & If(Char.IsPunctuation(line.Last.ToString.ToCharArray.Last), Nothing, "."), ok)
		Next
	End Sub

	Public Sub Lista_Logs(ByVal msg As String, ok As Boolean)
		Logs.Add(New Log With {.data = Now, .msg = msg, .ok = ok})

		With ListBox1
			.Items.Add(msg)
			If .Items.Count > 7 Then
				.TopIndex = .Items.Count - 7
			End If
			.Refresh()
		End With
		Application.DoEvents()
	End Sub

#End Region

#Region " ...ProcessCmdKey - Esc - encerra o programa "

	Protected Overrides Function ProcessCmdKey(ByRef msg As Message, ByVal keyData As Keys) As Boolean
		If keyData = Keys.Escape Then
			Me.Close()
			Return True
		End If
		Return MyBase.ProcessCmdKey(msg, keyData)
	End Function

#Region " TextBoxes_TextChanged - Inicializa LocalPFX e SenhaPFX "

	Private Sub TextBoxes_TextChanged(sender As Object, e As EventArgs) Handles LocalPFXTextBox.TextChanged, SenhaPFXTextBox.TextChanged
		If sender Is LocalPFXTextBox Then
			LocalPFX = Trim(LocalPFXTextBox.Text)
			Configuracao.CertificadoArquivo = LocalPFX
		ElseIf sender Is SenhaPFXTextBox Then
			SenhaPFX = Trim(SenhaPFXTextBox.Text)
			Configuracao.CertificadoSenha = SenhaPFX
		End If
	End Sub

#End Region

#End Region

End Class