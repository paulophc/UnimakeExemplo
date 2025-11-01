<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MPNSabra
	Inherits System.Windows.Forms.Form

	'Descartar substituições de formulário para limpar a lista de componentes.
	<System.Diagnostics.DebuggerNonUserCode()>
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing AndAlso components IsNot Nothing Then
				components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	'Exigido pelo Windows Form Designer
	Private components As System.ComponentModel.IContainer

	'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
	'Pode ser modificado usando o Windows Form Designer.  
	'Não o modifique usando o editor de códigos.
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		SplitContainer1 = New SplitContainer()
		LocalXMLTextBox = New TextBox()
		Label6 = New Label()
		CancelarNFeButton = New Button()
		EnviarCCeButton = New Button()
		EnviarXMLButton = New Button()
		EnviarNFeButton = New Button()
		ConsultarSituacaoNFeButton = New Button()
		ChaveNFeTextBox = New TextBox()
		NumFinalTextBox = New TextBox()
		NumInicialTextBox = New TextBox()
		Label5 = New Label()
		Label4 = New Label()
		Label3 = New Label()
		InutilizaçãoButton = New Button()
		SenhaPFXTextBox = New TextBox()
		LocalPFXTextBox = New TextBox()
		Label2 = New Label()
		Label1 = New Label()
		Estado_ServicoButton = New Button()
		Seleciona_Certificados_Instalados_WindowsCheckBox = New CheckBox()
		EncerrarButton = New Button()
		ListBox1 = New ListBox()
		CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
		SplitContainer1.Panel1.SuspendLayout()
		SplitContainer1.Panel2.SuspendLayout()
		SplitContainer1.SuspendLayout()
		SuspendLayout()
		' 
		' SplitContainer1
		' 
		SplitContainer1.Dock = DockStyle.Fill
		SplitContainer1.Location = New Point(0, 0)
		SplitContainer1.Name = "SplitContainer1"
		SplitContainer1.Orientation = Orientation.Horizontal
		' 
		' SplitContainer1.Panel1
		' 
		SplitContainer1.Panel1.Controls.Add(LocalXMLTextBox)
		SplitContainer1.Panel1.Controls.Add(Label6)
		SplitContainer1.Panel1.Controls.Add(CancelarNFeButton)
		SplitContainer1.Panel1.Controls.Add(EnviarCCeButton)
		SplitContainer1.Panel1.Controls.Add(EnviarXMLButton)
		SplitContainer1.Panel1.Controls.Add(EnviarNFeButton)
		SplitContainer1.Panel1.Controls.Add(ConsultarSituacaoNFeButton)
		SplitContainer1.Panel1.Controls.Add(ChaveNFeTextBox)
		SplitContainer1.Panel1.Controls.Add(NumFinalTextBox)
		SplitContainer1.Panel1.Controls.Add(NumInicialTextBox)
		SplitContainer1.Panel1.Controls.Add(Label5)
		SplitContainer1.Panel1.Controls.Add(Label4)
		SplitContainer1.Panel1.Controls.Add(Label3)
		SplitContainer1.Panel1.Controls.Add(InutilizaçãoButton)
		SplitContainer1.Panel1.Controls.Add(SenhaPFXTextBox)
		SplitContainer1.Panel1.Controls.Add(LocalPFXTextBox)
		SplitContainer1.Panel1.Controls.Add(Label2)
		SplitContainer1.Panel1.Controls.Add(Label1)
		SplitContainer1.Panel1.Controls.Add(Estado_ServicoButton)
		SplitContainer1.Panel1.Controls.Add(Seleciona_Certificados_Instalados_WindowsCheckBox)
		SplitContainer1.Panel1.Controls.Add(EncerrarButton)
		' 
		' SplitContainer1.Panel2
		' 
		SplitContainer1.Panel2.Controls.Add(ListBox1)
		SplitContainer1.Size = New Size(1143, 739)
		SplitContainer1.SplitterDistance = 550
		SplitContainer1.TabIndex = 0
		' 
		' LocalXMLTextBox
		' 
		LocalXMLTextBox.Location = New Point(333, 277)
		LocalXMLTextBox.Margin = New Padding(4, 6, 4, 6)
		LocalXMLTextBox.Name = "LocalXMLTextBox"
		LocalXMLTextBox.Size = New Size(760, 32)
		LocalXMLTextBox.TabIndex = 53
		LocalXMLTextBox.Text = "C:\Users\Paulo\Downloads\novo cliente\35250900613057000166550010000000101950496408-nfe.xml"
		' 
		' Label6
		' 
		Label6.AutoSize = True
		Label6.Location = New Point(54, 280)
		Label6.Margin = New Padding(4, 0, 4, 0)
		Label6.Name = "Label6"
		Label6.Size = New Size(261, 24)
		Label6.TabIndex = 52
		Label6.Text = "Local e nome do arquivo .XML"
		' 
		' CancelarNFeButton
		' 
		CancelarNFeButton.Location = New Point(366, 331)
		CancelarNFeButton.Margin = New Padding(4, 6, 4, 6)
		CancelarNFeButton.Name = "CancelarNFeButton"
		CancelarNFeButton.Size = New Size(124, 106)
		CancelarNFeButton.TabIndex = 46
		CancelarNFeButton.Text = "Cancelar NFe"
		CancelarNFeButton.UseVisualStyleBackColor = True
		' 
		' EnviarCCeButton
		' 
		EnviarCCeButton.Location = New Point(990, 331)
		EnviarCCeButton.Margin = New Padding(4, 6, 4, 6)
		EnviarCCeButton.Name = "EnviarCCeButton"
		EnviarCCeButton.Size = New Size(103, 106)
		EnviarCCeButton.TabIndex = 50
		EnviarCCeButton.Text = "Enviar Evento CCe"
		EnviarCCeButton.UseVisualStyleBackColor = True
		' 
		' EnviarXMLButton
		' 
		EnviarXMLButton.Location = New Point(868, 331)
		EnviarXMLButton.Margin = New Padding(4, 6, 4, 6)
		EnviarXMLButton.Name = "EnviarXMLButton"
		EnviarXMLButton.Size = New Size(87, 106)
		EnviarXMLButton.TabIndex = 49
		EnviarXMLButton.Text = "Enviar XML"
		EnviarXMLButton.UseVisualStyleBackColor = True
		' 
		' EnviarNFeButton
		' 
		EnviarNFeButton.Location = New Point(711, 331)
		EnviarNFeButton.Margin = New Padding(4, 6, 4, 6)
		EnviarNFeButton.Name = "EnviarNFeButton"
		EnviarNFeButton.Size = New Size(124, 106)
		EnviarNFeButton.TabIndex = 48
		EnviarNFeButton.Text = "Enviar NFe"
		EnviarNFeButton.UseVisualStyleBackColor = True
		' 
		' ConsultarSituacaoNFeButton
		' 
		ConsultarSituacaoNFeButton.Location = New Point(519, 331)
		ConsultarSituacaoNFeButton.Margin = New Padding(4, 6, 4, 6)
		ConsultarSituacaoNFeButton.Name = "ConsultarSituacaoNFeButton"
		ConsultarSituacaoNFeButton.Size = New Size(159, 106)
		ConsultarSituacaoNFeButton.TabIndex = 47
		ConsultarSituacaoNFeButton.Text = "Consultar Situação NFe"
		ConsultarSituacaoNFeButton.UseVisualStyleBackColor = True
		' 
		' ChaveNFeTextBox
		' 
		ChaveNFeTextBox.Location = New Point(333, 227)
		ChaveNFeTextBox.Margin = New Padding(4, 6, 4, 6)
		ChaveNFeTextBox.Name = "ChaveNFeTextBox"
		ChaveNFeTextBox.Size = New Size(760, 32)
		ChaveNFeTextBox.TabIndex = 43
		ChaveNFeTextBox.Text = "35250900613057000166550010000000101950496408"
		' 
		' NumFinalTextBox
		' 
		NumFinalTextBox.Location = New Point(333, 179)
		NumFinalTextBox.Margin = New Padding(4, 6, 4, 6)
		NumFinalTextBox.Name = "NumFinalTextBox"
		NumFinalTextBox.Size = New Size(215, 32)
		NumFinalTextBox.TabIndex = 42
		NumFinalTextBox.Text = "532"
		' 
		' NumInicialTextBox
		' 
		NumInicialTextBox.Location = New Point(333, 132)
		NumInicialTextBox.Margin = New Padding(4, 6, 4, 6)
		NumInicialTextBox.Name = "NumInicialTextBox"
		NumInicialTextBox.Size = New Size(215, 32)
		NumInicialTextBox.TabIndex = 41
		NumInicialTextBox.Text = "530"
		' 
		' Label5
		' 
		Label5.AutoSize = True
		Label5.Location = New Point(54, 242)
		Label5.Margin = New Padding(4, 0, 4, 0)
		Label5.Name = "Label5"
		Label5.Size = New Size(124, 24)
		Label5.TabIndex = 40
		Label5.Text = "Chave da NFe"
		' 
		' Label4
		' 
		Label4.AutoSize = True
		Label4.Location = New Point(49, 182)
		Label4.Margin = New Padding(4, 0, 4, 0)
		Label4.Name = "Label4"
		Label4.Size = New Size(123, 24)
		Label4.TabIndex = 39
		Label4.Text = "Número Final"
		' 
		' Label3
		' 
		Label3.AutoSize = True
		Label3.Location = New Point(49, 135)
		Label3.Margin = New Padding(4, 0, 4, 0)
		Label3.Name = "Label3"
		Label3.Size = New Size(132, 24)
		Label3.TabIndex = 38
		Label3.Text = "Número Inicial"
		' 
		' InutilizaçãoButton
		' 
		InutilizaçãoButton.Location = New Point(208, 331)
		InutilizaçãoButton.Margin = New Padding(4, 6, 4, 6)
		InutilizaçãoButton.Name = "InutilizaçãoButton"
		InutilizaçãoButton.Size = New Size(124, 106)
		InutilizaçãoButton.TabIndex = 45
		InutilizaçãoButton.Text = "Inutilização"
		InutilizaçãoButton.UseVisualStyleBackColor = True
		' 
		' SenhaPFXTextBox
		' 
		SenhaPFXTextBox.Location = New Point(333, 84)
		SenhaPFXTextBox.Margin = New Padding(4, 6, 4, 6)
		SenhaPFXTextBox.Name = "SenhaPFXTextBox"
		SenhaPFXTextBox.Size = New Size(215, 32)
		SenhaPFXTextBox.TabIndex = 37
		SenhaPFXTextBox.Text = "5bu2uldZkhmbsV"
		' 
		' LocalPFXTextBox
		' 
		LocalPFXTextBox.Location = New Point(333, 38)
		LocalPFXTextBox.Margin = New Padding(4, 6, 4, 6)
		LocalPFXTextBox.Name = "LocalPFXTextBox"
		LocalPFXTextBox.Size = New Size(760, 32)
		LocalPFXTextBox.TabIndex = 36
		LocalPFXTextBox.Text = "C:\Users\Paulo\Downloads\certificado-atma-v2026.pfx"
		' 
		' Label2
		' 
		Label2.AutoSize = True
		Label2.Location = New Point(49, 87)
		Label2.Margin = New Padding(4, 0, 4, 0)
		Label2.Name = "Label2"
		Label2.Size = New Size(283, 24)
		Label2.TabIndex = 35
		Label2.Text = "Senha do Certificado (PFX ou A3)"
		' 
		' Label1
		' 
		Label1.AutoSize = True
		Label1.Location = New Point(49, 41)
		Label1.Margin = New Padding(4, 0, 4, 0)
		Label1.Name = "Label1"
		Label1.Size = New Size(255, 24)
		Label1.TabIndex = 34
		Label1.Text = "Local e nome do arquivo .PFX"
		' 
		' Estado_ServicoButton
		' 
		Estado_ServicoButton.Location = New Point(57, 331)
		Estado_ServicoButton.Margin = New Padding(4, 6, 4, 6)
		Estado_ServicoButton.Name = "Estado_ServicoButton"
		Estado_ServicoButton.Size = New Size(124, 106)
		Estado_ServicoButton.TabIndex = 44
		Estado_ServicoButton.Text = "Estado do Serviço"
		Estado_ServicoButton.UseVisualStyleBackColor = True
		' 
		' Seleciona_Certificados_Instalados_WindowsCheckBox
		' 
		Seleciona_Certificados_Instalados_WindowsCheckBox.AutoSize = True
		Seleciona_Certificados_Instalados_WindowsCheckBox.Checked = True
		Seleciona_Certificados_Instalados_WindowsCheckBox.CheckState = CheckState.Checked
		Seleciona_Certificados_Instalados_WindowsCheckBox.Location = New Point(57, 483)
		Seleciona_Certificados_Instalados_WindowsCheckBox.Margin = New Padding(4, 6, 4, 6)
		Seleciona_Certificados_Instalados_WindowsCheckBox.Name = "Seleciona_Certificados_Instalados_WindowsCheckBox"
		Seleciona_Certificados_Instalados_WindowsCheckBox.Size = New Size(205, 28)
		Seleciona_Certificados_Instalados_WindowsCheckBox.TabIndex = 33
		Seleciona_Certificados_Instalados_WindowsCheckBox.Text = "Certificado Instalado"
		Seleciona_Certificados_Instalados_WindowsCheckBox.UseVisualStyleBackColor = True
		' 
		' EncerrarButton
		' 
		EncerrarButton.Location = New Point(464, 454)
		EncerrarButton.Margin = New Padding(4, 6, 4, 6)
		EncerrarButton.Name = "EncerrarButton"
		EncerrarButton.Size = New Size(124, 74)
		EncerrarButton.TabIndex = 51
		EncerrarButton.Text = "Encerrar"
		EncerrarButton.UseVisualStyleBackColor = True
		' 
		' ListBox1
		' 
		ListBox1.Dock = DockStyle.Fill
		ListBox1.FormattingEnabled = True
		ListBox1.ItemHeight = 24
		ListBox1.Location = New Point(0, 0)
		ListBox1.Name = "ListBox1"
		ListBox1.Size = New Size(1143, 185)
		ListBox1.TabIndex = 0
		' 
		' MPNSabra
		' 
		AutoScaleDimensions = New SizeF(10F, 24F)
		AutoScaleMode = AutoScaleMode.Font
		ClientSize = New Size(1143, 739)
		Controls.Add(SplitContainer1)
		Font = New Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
		Margin = New Padding(4, 6, 4, 6)
		Name = "MPNSabra"
		StartPosition = FormStartPosition.CenterScreen
		Text = "Exemplos de uso da Dll Unimake"
		SplitContainer1.Panel1.ResumeLayout(False)
		SplitContainer1.Panel1.PerformLayout()
		SplitContainer1.Panel2.ResumeLayout(False)
		CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
		SplitContainer1.ResumeLayout(False)
		ResumeLayout(False)

	End Sub

	Friend WithEvents SplitContainer1 As SplitContainer
	Friend WithEvents LocalXMLTextBox As TextBox
	Friend WithEvents Label6 As Label
	Friend WithEvents CancelarNFeButton As Button
	Friend WithEvents EnviarCCeButton As Button
	Friend WithEvents EnviarXMLButton As Button
	Friend WithEvents EnviarNFeButton As Button
	Friend WithEvents ConsultarSituacaoNFeButton As Button
	Friend WithEvents ChaveNFeTextBox As TextBox
	Friend WithEvents NumFinalTextBox As TextBox
	Friend WithEvents NumInicialTextBox As TextBox
	Friend WithEvents Label5 As Label
	Friend WithEvents Label4 As Label
	Friend WithEvents Label3 As Label
	Friend WithEvents InutilizaçãoButton As Button
	Friend WithEvents SenhaPFXTextBox As TextBox
	Friend WithEvents LocalPFXTextBox As TextBox
	Friend WithEvents Label2 As Label
	Friend WithEvents Label1 As Label
	Friend WithEvents Estado_ServicoButton As Button
	Friend WithEvents Seleciona_Certificados_Instalados_WindowsCheckBox As CheckBox
	Friend WithEvents EncerrarButton As Button
	Friend WithEvents ListBox1 As ListBox
End Class
