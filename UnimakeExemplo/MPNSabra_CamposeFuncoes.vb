Imports System.IO
Imports System.Net
Imports System.Xml
Imports System.Security.Cryptography.X509Certificates

Module MPNSabra_CamposeFuncoes
	Public Configuracao = New Unimake.Business.DFe.Servicos.Configuracao

	Public oX509Cert As New X509Certificate2()
	Public oCertificado As New X509Certificate2()
	Public SemCertificado As New X509Certificate2()

	Public LocalPFX As String
	Public SenhaPFX As String
	Public Versao = "4.00"
	Public cUF = 35 'SP
	Public CNPJ As String
	Public Serie As String
	Public TipoNF = 55
	Public TpAmb = 2

	Public Autorizacao As Object

	Public Logs As New List(Of Log)
	Public di_retorno As New DirectoryInfo("C:\Users\Paulo\Downloads\Teste Unimake\Retorno")
	Public di_erro As New DirectoryInfo("C:\Users\Paulo\Downloads\Teste Unimake\Erro")
	Public certificado_ja_validado As Boolean

#Region " Enumerações "

	Public Enum UFBrasil
		AC = 12
		AL = 27
		AP = 16
		AM = 13
		BA = 29
		CE = 23
		DF = 53
		ES = 32
		GO = 52
		MA = 21
		MT = 51
		MS = 50
		MG = 31
		PA = 15
		PB = 25
		PR = 41
		PE = 26
		PI = 22
		RJ = 33
		RN = 24
		RS = 43
		RO = 11
		RR = 14
		SC = 42
		SP = 35
		SE = 28
		[TO] = 17
		SUFRAMA = 90
		AN = 91
		SVCRS = 94
		SVCSP = 95
		SincChavesRSparaSVSP = 96
		EX = 99
		NaoDefinido = 0
	End Enum

	Public Enum SimNao
		Sim = 1
		Nao = 0
	End Enum

	Public Enum TipoEventoMDFe
		Desconhecido = 0
		CartaCorrecao = 110110
		Cancelamento = 110111
		Encerramento = 110112
		InclusaoCondutor = 110114
		InclusaoDFe = 110115
		EncerramentoFisco = 310112
		RegistroPassagem = 310620
		RegistroPassagemBRId = 510620
		LiberacaoPrazoCancelamento = 240170
	End Enum

	Public Enum TipoEmitenteMDFe
		PrestadorServicoTransporte = 1
		TransportadorCargaPropria = 2
		PrestadorServicoTransporteCteGlobalizado = 3
	End Enum

	Public Enum ModeloDFe
		NFe = 55
		NFCe = 65
		CTe = 57
		MDFe = 58
		CTeOS = 67
	End Enum

	Public Enum ModalidadeTransporteMDFe
		Rodoviario = 1
		Aereo = 2
		Aquaviario = 3
		Ferroviario = 4
	End Enum

	Public Enum TipoEmissao
		Normal = 1
		ContingenciaFSIA = 2
		RegimeEspecialNFF
		ContingenciaEPEC = 4
		ContingenciaFSDA = 5
		ContingenciaSVCAN = 6
		ContingenciaSVCRS = 7
		ContingenciaSVCSP = 8
		ContingenciaOffLine = 9
	End Enum

	Public Enum ProcessoEmissao
		AplicativoContribuinte = 0
		AvulsaPeloFisco = 1
		AvulsaPeloContribuinteSiteFisco = 2
		AplicativoFisco = 3
	End Enum

	Public Enum TipoProprietarioMDFe
		TACAgregado = 0
		TACIndependente = 1
		Outros = 2
		NaoDefinido = 99999
	End Enum

	Public Enum TipoRodado
		Truck = 1
		Toco = 2
		CavaloMecanico = 3
		VAN = 4
		Utilitario = 5
		Outros = 6
	End Enum

	Public Enum TipoCarroceriaMDFe
		NaoAplicavel = 0
		Aberta = 1
		FechadaBau = 2
		Granelera = 3
		PortaContainer = 4
		Sider = 5
	End Enum

	Public Enum TipoCargaMDFe
		GranelSolido = 1
		GranelLiquido = 2
		Frigorificada = 3
		Conteinerizada = 4
		CargaGeral = 5
		Neogranel = 6
		PerigosaGranelSolido = 7
		PerigosaGranelLiquido = 8
		PerigosaFrigorificada = 9
		PerigosaConteinerizada = 10
		PerigosaCargaGeral = 11
	End Enum

	Public Enum ResponsavelSeguroMDFe
		EmitenteMDFe = 1
		ContratanteServicoTransporte = 2
	End Enum

	Public Enum CodigoUnidadeMedidaMDFe
		KG = 1
		TON = 2
	End Enum

	Public Enum TipoDFe
		Desconhecido = -1
		NFe = 0
		NFCe = 1
		CTe = 2
		CTeOS = 3
		MDFe = 4
		NFSe = 5
		SAT = 6
		CFe = 7
		GNRE = 8
	End Enum

	Public Enum IndicadorPresenca
		NaoSeAplica = 0
		OperacaoPresencial = 1
		OperacaoInternet = 2
		OperacaoTeleAtendimento = 3
		NFCeEntregaDomicilio = 4
		PresencialForaEstabelecimento = 5
		OperacaoOutros = 9
	End Enum

	Public Enum IndicadorIntermediario
		OperacaoSemIntermediador = 0
		OperacaoSitePlataformaTerceiro = 1
	End Enum

#End Region

#Region " Configurar - Inicializa alguns parametros da Configuração "

	Public Sub Configurar()
		Configuracao.CodigoUF = cUF
		Configuracao.Servico = 0
		Configuracao.CertificadoDigital = oCertificado
		Configuracao.CertificadoArquivo = Trim(MPNSabra.LocalPFXTextBox.Text)
		Configuracao.CertificadoSenha = Trim(MPNSabra.SenhaPFXTextBox.Text)
		Configuracao.TipoEMissao = TipoEmissao.Normal
		Configuracao.TipoAmbiente = TpAmb
		Configuracao.SchemaVersao = Versao

		If TipoNF = 55 Then
			Configuracao.Modelo = ModeloDFe.NFe
			Configuracao.TipoDfe = TipoDFe.NFe
		Else
			Configuracao.Modelo = ModeloDFe.NFCe
			Configuracao.TipoDfe = TipoDFe.NFCe
		End If
		' configuracao.TpEmiss = "1"
		'  configuracao.xServ = "STATUS"
	End Sub

#End Region

#Region " Le_Arquivo_Ini - Le a informação do arquivo MSABRA.ini "

	''' <summary>
	''' Lê o arquivo INI de configuração do sistema
	''' </summary>
	''' <param name="arquivo"></param>
	Public Sub Le_Arquivo_Ini(ByVal arquivo As String)
		Dim fi = New FileInfo(arquivo)

		If fi.Exists Then
			Dim sr As StreamReader = fi.OpenText()
			Dim line As String
			Dim sline As String()

			Do
				line = sr.ReadLine()

				If line IsNot Nothing Then
					If line.StartsWith("TipoNF") Then
						sline = line.Split("="c)
						TipoNF = Val(Trim(sline(1)))
					ElseIf line.StartsWith("cUF") Then
						sline = line.Split("="c)
						cUF = Val(Trim(sline(1)))
					ElseIf line.StartsWith("Serie") Then
						sline = line.Split("="c)
						Serie = Trim(sline(1))
					ElseIf line.StartsWith("LocalPFX") Then
						sline = line.Split("="c)
						LocalPFX = Trim(sline(1))
					ElseIf line.StartsWith("SenhaPFX") Then
						sline = line.Split("="c)
						SenhaPFX = Trim(sline(1))
					ElseIf line.StartsWith("CNPJ") Then
						sline = line.Split("="c)
						CNPJ = Trim(sline(1))
					ElseIf line.StartsWith("TpAmb") Then
						sline = line.Split("="c)
						TpAmb = Val(Trim(sline(1)))
					ElseIf line.StartsWith("Versao") Then
						sline = line.Split("="c)
						Versao = Trim(sline(1))
					End If
				End If
			Loop Until line Is Nothing

			sr.Close()
		Else
			MPNSabra.Set_Logs("Arquivo de Inicialização não encontrado." & vbCrLf & "O sistema será encerrado.", False)
		End If
	End Sub

#End Region

#Region " Executar_Autorizacao - Executa a autorização Autorizacao.Executar "

	Function Executar_Autorizacao() As Boolean
		Dim ok = True

		Try
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

			Autorizacao.Executar
		Catch ex As Exception
			MPNSabra.Set_Logs("Falha detectada ao verificar o certificado digital." & vbCrLf & ex.Message, False)
			ok = False
		End Try

		Return ok
	End Function

#End Region

#Region " Preencher - Preenche com zeros à esquerda "

	''' <summary>
	''' Preenche uma string com zeros à esquerda até o tamanho desejado
	''' </summary>
	''' <param name="campo">String a ser preenchida</param>
	''' <param name="digitos">Tamanho desejado</param>
	''' <returns>String preenchida</returns>
	Public Function Preencher(ByVal campo As String, ByVal digitos As String) As String

		' Recebe uma string (campo) e retorna uma string apenas com caracteres de 0 a 9 , no tamanho desejado.
		' A string será completada com zeros à esquerda até completar o tamanho do campo.

		Dim x As Short
		Dim Z As Short
		Dim y As String = ""
		Dim Linha1 As String
		x = 1
		Linha1 = Trim(campo)
		Z = Len(Trim(Linha1))
		While x <= Z
			If Mid(Linha1, x, 1) = "0" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "1" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "2" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "3" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "4" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "5" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "6" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "7" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "8" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			If Mid(Linha1, x, 1) = "9" Then
				y = Trim(y) & Mid(Linha1, x, 1)
			End If
			x = x + 1
		End While
		x = Val(digitos)
		Z = Len(Trim(y))
		If x > Z Then
			Z = x
		End If
		Linha1 = Mid(y, Z - x + 1, x)
		Linha1 = New String("0", x - Len(Trim(Linha1))) & Trim(Linha1)

		Return Trim(Linha1)
	End Function


#End Region

#Region " FormatarXmlLegivel - Formata uma string XML para ficar legível "
	''' <summary>
	''' Formata uma string XML para ficar legível com indentação
	''' </summary>
	''' <param name="xmlString">String XML a ser formatada</param>
	''' <returns>String XML formatada</returns>
	Public Function FormatarXmlLegivel(xmlString As String) As String
		' Cria um StringWriter para armazenar o XML formatado
		Dim sw As New StringWriter()
		' Cria um XmlTextWriter configurado para indentação
		Dim writer As New XmlTextWriter(sw)
		writer.Formatting = Formatting.Indented
		writer.Indentation = 4 ' Define o número de espaços para indentação (opcional, padrão é 4)

		' Carrega a string XML em um objeto XmlDocument
		Dim doc As New XmlDocument()
		Try
			doc.LoadXml(xmlString)
			' Salva o documento no writer, que aplica a formatação
			doc.Save(writer)
		Catch ex As XmlException
			' Lida com erros de XML inválido, se necessário
			Return "Erro ao formatar XML: " & ex.Message
		Finally
			writer.Close()
		End Try

		' Retorna a string formatada
		Return sw.ToString()
	End Function

#End Region

#Region " FormatarXmlLegivelLinq - Formata uma string XML para ficar legível usando LINQ to XML "

	''' <summary>
	''' Formata uma string XML para ficar legível com indentação usando LINQ to XML
	''' </summary>
	''' <param name="xmlString">String XML a ser formatada</param>
	''' <returns>String XML formatada</returns>
	Public Function FormatarXmlLegivelLinq(xmlString As String) As String
		Try
			' Analisa a string XML em um XDocument
			Dim xDocument As XDocument = XDocument.Parse(xmlString)

			' O método ToString() formata automaticamente o XML com indentação
			Dim formattedXml As String = xDocument.ToString()

			' Opcional: Se a declaração XML (<?xml version...>) for importante, pode ser adicionada manualmente.
			' Por padrão, ToString() não inclui a declaração, a menos que especificado.

			Return formattedXml

		Catch ex As Exception
			' Lida com erros de XML inválido, se necessário
			Return "Erro ao formatar XML: " & ex.Message
		End Try
	End Function

#End Region

End Module
