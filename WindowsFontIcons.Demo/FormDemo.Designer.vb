<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDemo
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TableLayoutPanelContainer = New TableLayoutPanel()
        PanelSearch = New Panel()
        TextBoxSearch = New TextBox()
        LabelSearch = New Label()
        PanelColor = New Panel()
        TableLayoutPanelColor = New TableLayoutPanel()
        PanelColorPreview = New Panel()
        ButtonColor = New Button()
        LabelColor = New Label()
        PanelSpacing = New Panel()
        NumericUpDownSpacing = New NumericUpDown()
        LabelSpacing = New Label()
        PanelSize = New Panel()
        NumericUpDownSize = New NumericUpDown()
        LabelSize = New Label()
        PanelFontProvider = New Panel()
        ComboBoxFontProvider = New ComboBox()
        LabelFontProvider = New Label()
        DataGridViewGlyphs = New DataGridView()
        ColorDialogGlyph = New ColorDialog()
        TableLayoutPanelContainer.SuspendLayout()
        PanelSearch.SuspendLayout()
        PanelColor.SuspendLayout()
        TableLayoutPanelColor.SuspendLayout()
        PanelSpacing.SuspendLayout()
        CType(NumericUpDownSpacing, ComponentModel.ISupportInitialize).BeginInit()
        PanelSize.SuspendLayout()
        CType(NumericUpDownSize, ComponentModel.ISupportInitialize).BeginInit()
        PanelFontProvider.SuspendLayout()
        CType(DataGridViewGlyphs, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' TableLayoutPanelContainer
        ' 
        TableLayoutPanelContainer.ColumnCount = 4
        TableLayoutPanelContainer.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200F))
        TableLayoutPanelContainer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanelContainer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanelContainer.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanelContainer.Controls.Add(PanelSearch, 1, 1)
        TableLayoutPanelContainer.Controls.Add(PanelColor, 3, 0)
        TableLayoutPanelContainer.Controls.Add(PanelSpacing, 2, 0)
        TableLayoutPanelContainer.Controls.Add(PanelSize, 1, 0)
        TableLayoutPanelContainer.Controls.Add(PanelFontProvider, 0, 0)
        TableLayoutPanelContainer.Controls.Add(DataGridViewGlyphs, 0, 2)
        TableLayoutPanelContainer.Dock = DockStyle.Fill
        TableLayoutPanelContainer.Location = New Point(0, 0)
        TableLayoutPanelContainer.Margin = New Padding(0)
        TableLayoutPanelContainer.Name = "TableLayoutPanelContainer"
        TableLayoutPanelContainer.Padding = New Padding(6)
        TableLayoutPanelContainer.RowCount = 3
        TableLayoutPanelContainer.RowStyles.Add(New RowStyle())
        TableLayoutPanelContainer.RowStyles.Add(New RowStyle())
        TableLayoutPanelContainer.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanelContainer.Size = New Size(800, 450)
        TableLayoutPanelContainer.TabIndex = 0
        ' 
        ' PanelSearch
        ' 
        PanelSearch.AutoSize = True
        PanelSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink
        TableLayoutPanelContainer.SetColumnSpan(PanelSearch, 2)
        PanelSearch.Controls.Add(TextBoxSearch)
        PanelSearch.Controls.Add(LabelSearch)
        PanelSearch.Dock = DockStyle.Fill
        PanelSearch.Location = New Point(206, 50)
        PanelSearch.Margin = New Padding(0)
        PanelSearch.Name = "PanelSearch"
        PanelSearch.Padding = New Padding(6, 0, 6, 6)
        PanelSearch.Size = New Size(392, 44)
        PanelSearch.TabIndex = 5
        ' 
        ' TextBoxSearch
        ' 
        TextBoxSearch.Dock = DockStyle.Top
        TextBoxSearch.Location = New Point(6, 15)
        TextBoxSearch.Name = "TextBoxSearch"
        TextBoxSearch.Size = New Size(380, 23)
        TextBoxSearch.TabIndex = 1
        ' 
        ' LabelSearch
        ' 
        LabelSearch.AutoSize = True
        LabelSearch.Dock = DockStyle.Top
        LabelSearch.Location = New Point(6, 0)
        LabelSearch.Margin = New Padding(0)
        LabelSearch.Name = "LabelSearch"
        LabelSearch.Size = New Size(42, 15)
        LabelSearch.TabIndex = 0
        LabelSearch.Text = "Search"
        ' 
        ' PanelColor
        ' 
        PanelColor.AutoSize = True
        PanelColor.AutoSizeMode = AutoSizeMode.GrowAndShrink
        PanelColor.Controls.Add(TableLayoutPanelColor)
        PanelColor.Controls.Add(LabelColor)
        PanelColor.Dock = DockStyle.Fill
        PanelColor.Location = New Point(598, 6)
        PanelColor.Margin = New Padding(0)
        PanelColor.Name = "PanelColor"
        PanelColor.Padding = New Padding(0, 0, 0, 6)
        PanelColor.Size = New Size(196, 44)
        PanelColor.TabIndex = 3
        ' 
        ' TableLayoutPanelColor
        ' 
        TableLayoutPanelColor.ColumnCount = 2
        TableLayoutPanelColor.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 30F))
        TableLayoutPanelColor.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100F))
        TableLayoutPanelColor.Controls.Add(PanelColorPreview, 0, 0)
        TableLayoutPanelColor.Controls.Add(ButtonColor, 1, 0)
        TableLayoutPanelColor.Dock = DockStyle.Top
        TableLayoutPanelColor.Location = New Point(0, 15)
        TableLayoutPanelColor.Margin = New Padding(0)
        TableLayoutPanelColor.Name = "TableLayoutPanelColor"
        TableLayoutPanelColor.RowCount = 1
        TableLayoutPanelColor.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        TableLayoutPanelColor.Size = New Size(196, 23)
        TableLayoutPanelColor.TabIndex = 1
        ' 
        ' PanelColorPreview
        ' 
        PanelColorPreview.BackColor = SystemColors.ControlText
        PanelColorPreview.Dock = DockStyle.Fill
        PanelColorPreview.Location = New Point(0, 0)
        PanelColorPreview.Margin = New Padding(0, 0, 6, 0)
        PanelColorPreview.Name = "PanelColorPreview"
        PanelColorPreview.Size = New Size(24, 23)
        PanelColorPreview.TabIndex = 0
        ' 
        ' ButtonColor
        ' 
        ButtonColor.Dock = DockStyle.Fill
        ButtonColor.Location = New Point(30, 0)
        ButtonColor.Margin = New Padding(0)
        ButtonColor.Name = "ButtonColor"
        ButtonColor.Size = New Size(166, 23)
        ButtonColor.TabIndex = 1
        ButtonColor.Text = "Choose"
        ButtonColor.UseVisualStyleBackColor = True
        ' 
        ' LabelColor
        ' 
        LabelColor.AutoSize = True
        LabelColor.Dock = DockStyle.Top
        LabelColor.Location = New Point(0, 0)
        LabelColor.Margin = New Padding(0)
        LabelColor.Name = "LabelColor"
        LabelColor.Size = New Size(36, 15)
        LabelColor.TabIndex = 0
        LabelColor.Text = "Color"
        ' 
        ' PanelSpacing
        ' 
        PanelSpacing.AutoSize = True
        PanelSpacing.AutoSizeMode = AutoSizeMode.GrowAndShrink
        PanelSpacing.Controls.Add(NumericUpDownSpacing)
        PanelSpacing.Controls.Add(LabelSpacing)
        PanelSpacing.Dock = DockStyle.Fill
        PanelSpacing.Location = New Point(402, 6)
        PanelSpacing.Margin = New Padding(0)
        PanelSpacing.Name = "PanelSpacing"
        PanelSpacing.Padding = New Padding(0, 0, 6, 6)
        PanelSpacing.Size = New Size(196, 44)
        PanelSpacing.TabIndex = 2
        ' 
        ' NumericUpDownSpacing
        ' 
        NumericUpDownSpacing.Dock = DockStyle.Top
        NumericUpDownSpacing.Location = New Point(0, 15)
        NumericUpDownSpacing.Maximum = New Decimal(New Integer() {72, 0, 0, 0})
        NumericUpDownSpacing.Name = "NumericUpDownSpacing"
        NumericUpDownSpacing.Size = New Size(190, 23)
        NumericUpDownSpacing.TabIndex = 1
        ' 
        ' LabelSpacing
        ' 
        LabelSpacing.AutoSize = True
        LabelSpacing.Dock = DockStyle.Top
        LabelSpacing.Location = New Point(0, 0)
        LabelSpacing.Margin = New Padding(0)
        LabelSpacing.Name = "LabelSpacing"
        LabelSpacing.Size = New Size(72, 15)
        LabelSpacing.TabIndex = 0
        LabelSpacing.Text = "Spacing (px)"
        ' 
        ' PanelSize
        ' 
        PanelSize.AutoSize = True
        PanelSize.AutoSizeMode = AutoSizeMode.GrowAndShrink
        PanelSize.Controls.Add(NumericUpDownSize)
        PanelSize.Controls.Add(LabelSize)
        PanelSize.Dock = DockStyle.Fill
        PanelSize.Location = New Point(206, 6)
        PanelSize.Margin = New Padding(0)
        PanelSize.Name = "PanelSize"
        PanelSize.Padding = New Padding(0, 0, 6, 6)
        PanelSize.Size = New Size(196, 44)
        PanelSize.TabIndex = 1
        ' 
        ' NumericUpDownSize
        ' 
        NumericUpDownSize.Dock = DockStyle.Top
        NumericUpDownSize.Location = New Point(0, 15)
        NumericUpDownSize.Maximum = New Decimal(New Integer() {72, 0, 0, 0})
        NumericUpDownSize.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NumericUpDownSize.Name = "NumericUpDownSize"
        NumericUpDownSize.Size = New Size(190, 23)
        NumericUpDownSize.TabIndex = 1
        NumericUpDownSize.Value = New Decimal(New Integer() {16, 0, 0, 0})
        ' 
        ' LabelSize
        ' 
        LabelSize.AutoSize = True
        LabelSize.Dock = DockStyle.Top
        LabelSize.Location = New Point(0, 0)
        LabelSize.Margin = New Padding(0)
        LabelSize.Name = "LabelSize"
        LabelSize.Size = New Size(50, 15)
        LabelSize.TabIndex = 0
        LabelSize.Text = "Size (px)"
        ' 
        ' PanelFontProvider
        ' 
        PanelFontProvider.AutoSize = True
        PanelFontProvider.AutoSizeMode = AutoSizeMode.GrowAndShrink
        PanelFontProvider.Controls.Add(ComboBoxFontProvider)
        PanelFontProvider.Controls.Add(LabelFontProvider)
        PanelFontProvider.Dock = DockStyle.Fill
        PanelFontProvider.Location = New Point(6, 6)
        PanelFontProvider.Margin = New Padding(0)
        PanelFontProvider.Name = "PanelFontProvider"
        PanelFontProvider.Padding = New Padding(6, 0, 6, 6)
        PanelFontProvider.Size = New Size(200, 44)
        PanelFontProvider.TabIndex = 0
        ' 
        ' ComboBoxFontProvider
        ' 
        ComboBoxFontProvider.Dock = DockStyle.Top
        ComboBoxFontProvider.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBoxFontProvider.FormattingEnabled = True
        ComboBoxFontProvider.Location = New Point(6, 15)
        ComboBoxFontProvider.Name = "ComboBoxFontProvider"
        ComboBoxFontProvider.Size = New Size(188, 23)
        ComboBoxFontProvider.TabIndex = 1
        ' 
        ' LabelFontProvider
        ' 
        LabelFontProvider.AutoSize = True
        LabelFontProvider.Dock = DockStyle.Top
        LabelFontProvider.Location = New Point(6, 0)
        LabelFontProvider.Margin = New Padding(0)
        LabelFontProvider.Name = "LabelFontProvider"
        LabelFontProvider.Size = New Size(78, 15)
        LabelFontProvider.TabIndex = 0
        LabelFontProvider.Text = "Font Provider"
        ' 
        ' DataGridViewGlyphs
        ' 
        DataGridViewGlyphs.AllowUserToAddRows = False
        DataGridViewGlyphs.AllowUserToDeleteRows = False
        DataGridViewGlyphs.BackgroundColor = SystemColors.Control
        DataGridViewGlyphs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        TableLayoutPanelContainer.SetColumnSpan(DataGridViewGlyphs, 4)
        DataGridViewGlyphs.Dock = DockStyle.Fill
        DataGridViewGlyphs.Location = New Point(12, 106)
        DataGridViewGlyphs.Margin = New Padding(6, 12, 6, 12)
        DataGridViewGlyphs.Name = "DataGridViewGlyphs"
        DataGridViewGlyphs.Size = New Size(776, 326)
        DataGridViewGlyphs.TabIndex = 4
        ' 
        ' FormDemo
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Window
        ClientSize = New Size(800, 450)
        Controls.Add(TableLayoutPanelContainer)
        Name = "FormDemo"
        Text = "WindowsFontIcons Demo"
        TableLayoutPanelContainer.ResumeLayout(False)
        TableLayoutPanelContainer.PerformLayout()
        PanelSearch.ResumeLayout(False)
        PanelSearch.PerformLayout()
        PanelColor.ResumeLayout(False)
        PanelColor.PerformLayout()
        TableLayoutPanelColor.ResumeLayout(False)
        PanelSpacing.ResumeLayout(False)
        PanelSpacing.PerformLayout()
        CType(NumericUpDownSpacing, ComponentModel.ISupportInitialize).EndInit()
        PanelSize.ResumeLayout(False)
        PanelSize.PerformLayout()
        CType(NumericUpDownSize, ComponentModel.ISupportInitialize).EndInit()
        PanelFontProvider.ResumeLayout(False)
        PanelFontProvider.PerformLayout()
        CType(DataGridViewGlyphs, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanelContainer As TableLayoutPanel
    Friend WithEvents PanelSize As Panel
    Friend WithEvents LabelSize As Label
    Friend WithEvents PanelFontProvider As Panel
    Friend WithEvents ComboBoxFontProvider As ComboBox
    Friend WithEvents LabelFontProvider As Label
    Friend WithEvents PanelColor As Panel
    Friend WithEvents TableLayoutPanelColor As TableLayoutPanel
    Friend WithEvents PanelColorPreview As Panel
    Friend WithEvents ButtonColor As Button
    Friend WithEvents LabelColor As Label
    Friend WithEvents PanelSpacing As Panel
    Friend WithEvents NumericUpDownSpacing As NumericUpDown
    Friend WithEvents LabelSpacing As Label
    Friend WithEvents NumericUpDownSize As NumericUpDown
    Friend WithEvents PanelSearch As Panel
    Friend WithEvents TextBoxSearch As TextBox
    Friend WithEvents LabelSearch As Label
    Friend WithEvents DataGridViewGlyphs As DataGridView
    Friend WithEvents ColorDialogGlyph As ColorDialog

End Class
