Imports System.Drawing.Text
Imports WindowsFontIcons.Providers

Public Class FormDemo

    Private ReadOnly _images As New List(Of Bitmap)
    Private _glyphColor As Color = SystemColors.ControlText
    Private _initialized As Boolean

    Private Sub FormDemo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Using g As Graphics = CreateGraphics()
            Dim pixels As Decimal = Font.SizeInPoints * (g.DpiY / 72)
            NumericUpDownSize.Value = pixels
        End Using
        PanelColorPreview.BackColor = _glyphColor
        TableLayoutPanelColor.Height = NumericUpDownSize.Height

        ConfigureGrid()

        Try
            LoadProviders()
        Catch ex As NotSupportedException
            MessageBox.Show(Me, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
            Return
        End Try

        _initialized = True

        RefreshGallery()
    End Sub

    Private Sub FormDemo_Disposed(sender As Object, e As EventArgs) Handles MyBase.Disposed
        DisposeGalleryImages()
    End Sub

    Private Sub ButtonColor_Click(sender As Object, e As EventArgs) Handles ButtonColor.Click
        ColorDialogGlyph.Color = _glyphColor
        ColorDialogGlyph.FullOpen = True

        If (ColorDialogGlyph.ShowDialog(Me) = DialogResult.OK) Then
            _glyphColor = ColorDialogGlyph.Color
            PanelColorPreview.BackColor = _glyphColor

            RefreshGallery()
        End If
    End Sub

    Private Sub RenderingOptionsChanged(sender As Object, e As EventArgs) Handles ComboBoxFontProvider.SelectedIndexChanged,
        NumericUpDownSize.ValueChanged,
        NumericUpDownSpacing.ValueChanged

        RefreshGallery()
    End Sub

    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
        If (_initialized) Then
            ApplySearchFilter()
        End If
    End Sub

    Private Sub ApplySearchFilter()
        Dim search As String = TextBoxSearch.Text.Trim()

        With DataGridViewGlyphs
            .CurrentCell = Nothing
            .ClearSelection()

            For Each row As DataGridViewRow In .Rows
                Dim glyphName As String = Convert.ToString(row.Cells("Glyph").Value)
                Dim codePoint As String = Convert.ToString(row.Cells("CodePoint").Value)

                row.Visible = search.Length = 0 OrElse
                    glyphName.Contains(search, StringComparison.OrdinalIgnoreCase) OrElse
                    codePoint.Contains(search, StringComparison.OrdinalIgnoreCase)
            Next
        End With
    End Sub

    Private Sub ClearGallery()
        DataGridViewGlyphs.Rows.Clear()
        DisposeGalleryImages()
    End Sub

    Private Sub ConfigureGrid()
        Dim previewColumn As New DataGridViewImageColumn() With {
            .Name = "Preview",
            .HeaderText = "Preview",
            .ImageLayout = DataGridViewImageCellLayout.Normal,
            .SortMode = DataGridViewColumnSortMode.NotSortable,
            .Width = 80
        }

        previewColumn.DefaultCellStyle.NullValue = Nothing

        Dim glyphColumn As New DataGridViewTextBoxColumn() With {
            .Name = "Glyph",
            .HeaderText = "Glyph",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        }

        Dim codePointColumn As New DataGridViewTextBoxColumn() With {
            .Name = "CodePoint",
            .HeaderText = "Code Point",
            .Width = 100
        }

        Dim statusColumn As New DataGridViewTextBoxColumn() With {
            .Name = "Status",
            .HeaderText = "Status",
            .Width = 120
        }

        With DataGridViewGlyphs
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AutoGenerateColumns = False
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            .MultiSelect = False
            .ReadOnly = True
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect

            .Columns.Clear()
            .Columns.AddRange(previewColumn, glyphColumn, codePointColumn, statusColumn)
        End With
    End Sub

    Private Sub DisposeGalleryImages()
        For Each image As Bitmap In _images
            image.Dispose()
        Next

        _images.Clear()
    End Sub

    Private Sub LoadProviders()
        Dim defaultProvider As IGlyphProvider = GlyphProviderFactory.CreateDefault()

        ComboBoxFontProvider.Items.Clear()
        ComboBoxFontProvider.Items.Add(
            New ProviderOption(defaultProvider, $"Automatic ({defaultProvider.GetFontFamilyName()})")
        )

        Dim fontNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Using fonts As New InstalledFontCollection()
            For Each family As FontFamily In fonts.Families
                Using family
                    fontNames.Add(family.Name)
                End Using
            Next
        End Using

        Dim providers As IGlyphProvider() = {
            New SegoeFluentIconsGlyphProvider(),
            New SegoeMDL2AssetsGlyphProvider(),
            New SegoeUISymbolGlyphProvider()
        }

        For Each provider As IGlyphProvider In providers
            Dim fontName As String = provider.GetFontFamilyName()

            If (fontNames.Contains(fontName)) Then
                ComboBoxFontProvider.Items.Add(New ProviderOption(provider, fontName))
            End If
        Next

        ComboBoxFontProvider.SelectedIndex = 0
    End Sub

    Private Sub RefreshGallery()
        If (Not _initialized) Then
            Return
        End If

        Dim selectedOption As ProviderOption = TryCast(ComboBoxFontProvider.SelectedItem, ProviderOption)

        If (selectedOption Is Nothing) Then
            Return
        End If

        Dim provider As IGlyphProvider = selectedOption.Provider
        Dim size As Integer = CInt(NumericUpDownSize.Value)
        Dim spacing As Integer = CInt(NumericUpDownSpacing.Value)

        DataGridViewGlyphs.SuspendLayout()

        Try
            ClearGallery()

            DataGridViewGlyphs.Columns("Preview").Width = Math.Max(80, size + spacing + 12)
            DataGridViewGlyphs.RowTemplate.Height = Math.Max(24, size + 8)

            For Each glyph As Glyph In [Enum].GetValues(Of Glyph)().OrderBy(Function(value) value.ToString(), StringComparer.OrdinalIgnoreCase)
                Dim glyphName As String = glyph.ToString()
                Dim codePoint As Integer

                Try
                    codePoint = provider.GetCodePoint(glyph)
                Catch ex As NotSupportedException
                    DataGridViewGlyphs.Rows.Add(Nothing, glyphName, "N/A", "Unsupported")
                    Continue For
                End Try

                Dim image As Bitmap = FontIcons.GetImage(provider, glyph, size, _glyphColor, spacing)

                _images.Add(image)

                DataGridViewGlyphs.Rows.Add(image, glyphName, $"U+{codePoint:X4}", "Supported")
            Next

            ApplySearchFilter()
        Finally
            DataGridViewGlyphs.ResumeLayout()
        End Try
    End Sub

End Class
