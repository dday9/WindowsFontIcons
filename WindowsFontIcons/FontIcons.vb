Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports WindowsFontIcons.Providers

''' <summary>
''' Provides methods for rendering Windows icon font glyphs as transparent bitmap images.
''' </summary>
Public NotInheritable Class FontIcons

    Private Shared ReadOnly DefaultProvider As New Lazy(Of IGlyphProvider)(
        AddressOf CreateDefault
    )

    Private Sub New()
    End Sub

    ''' <summary>
    ''' Renders a glyph using the automatically selected font provider.
    ''' </summary>
    ''' <param name="glyph">The font-independent glyph to render.</param>
    ''' <param name="size">The width and height of the glyph area, in pixels. Defaults to 16.</param>
    ''' <param name="color">The color of the glyph. If empty, <see cref="SystemColors.ControlText"/> is used.</param>
    ''' <param name="spacing">Additional transparent spacing, in pixels, to the right of the glyph. Defaults to 0.</param>
    ''' <returns>
    ''' A new transparent <see cref="Bitmap"/> with a width of <paramref name="size"/> plus
    ''' <paramref name="spacing"/> and a height of <paramref name="size"/>.
    ''' </returns>
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' <paramref name="size"/> is less than or equal to zero,
    ''' <paramref name="spacing"/> is negative, or
    ''' <paramref name="glyph"/> is outside the provider's mapping.
    ''' </exception>
    ''' <exception cref="NotSupportedException">
    ''' No supported icon font is installed, or the selected provider does not support the requested glyph.
    ''' </exception>
    ''' <remarks>
    ''' The default font provider is selected on first use and reused for subsequent calls.
    ''' Unsupported glyphs are not retried using other installed fonts.
    ''' The glyph is scaled proportionally and centered within the requested glyph area.
    ''' The caller is responsible for disposing of the returned bitmap when it is no longer needed.
    ''' </remarks>
    Public Shared Function GetImage(
        glyph As Glyph,
        Optional size As Integer = 16,
        Optional color As Color = Nothing,
        Optional spacing As Integer = 0
    ) As Bitmap

        Return GetImage(DefaultProvider.Value, glyph, size, color, spacing)
    End Function

    ''' <summary>
    ''' Renders a glyph using the specified font provider.
    ''' </summary>
    ''' <param name="provider">The provider supplying the font family and glyph mappings.</param>
    ''' <param name="glyph">The font-independent glyph to render.</param>
    ''' <param name="size">The width and height of the glyph area, in pixels. Defaults to 16.</param>
    ''' <param name="color">The color of the glyph. If empty, <see cref="SystemColors.ControlText"/> is used.</param>
    ''' <param name="spacing">Additional transparent spacing, in pixels, to the right of the glyph. Defaults to 0.</param>
    ''' <returns>
    ''' A new transparent <see cref="Bitmap"/> with a width of <paramref name="size"/> plus
    ''' <paramref name="spacing"/> and a height of <paramref name="size"/>.
    ''' </returns>
    ''' <exception cref="ArgumentNullException">
    ''' <paramref name="provider"/> is <c>Nothing</c>.
    ''' </exception>
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' <paramref name="size"/> is less than or equal to zero,
    ''' <paramref name="spacing"/> is negative,
    ''' <paramref name="glyph"/> is outside the provider's mapping,
    ''' or the provider supplies an invalid Unicode code point.
    ''' </exception>
    ''' <exception cref="ArgumentException">
    ''' The font family specified by <paramref name="provider"/> is unavailable.
    ''' </exception>
    ''' <exception cref="NotSupportedException">
    ''' The specified provider does not support the requested glyph.
    ''' </exception>
    ''' <remarks>
    ''' The font associated with the specified provider must be installed on the system.
    ''' The glyph is scaled proportionally and centered within the requested glyph area.
    ''' The caller is responsible for disposing of the returned bitmap when it is no longer needed.
    ''' </remarks>
    Public Shared Function GetImage(
        provider As IGlyphProvider,
        glyph As Glyph,
        Optional size As Integer = 16,
        Optional color As Color = Nothing,
        Optional spacing As Integer = 0
    ) As Bitmap
        ArgumentNullException.ThrowIfNull(provider, NameOf(provider))
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size, NameOf(size))
        ArgumentOutOfRangeException.ThrowIfNegative(spacing, NameOf(spacing))

        If (color.IsEmpty) Then
            color = SystemColors.ControlText
        End If

        Dim codePoint As Integer = provider.GetCodePoint(glyph)
        Dim image As New Bitmap(size + spacing, size, PixelFormat.Format32bppArgb)

        Try
            Using graphics As Graphics = Graphics.FromImage(image),
                family As New FontFamily(provider.GetFontFamilyName()),
                path As New GraphicsPath(),
                brush As New SolidBrush(color),
                format As StringFormat = StringFormat.GenericDefault

                graphics.Clear(Color.Transparent)
                graphics.SmoothingMode = SmoothingMode.AntiAlias
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

                path.AddString(
                    s:=Char.ConvertFromUtf32(codePoint),
                    family:=family,
                    style:=Convert.ToInt32(FontStyle.Regular),
                    emSize:=size,
                    origin:=PointF.Empty,
                    format:=format
                )

                Dim bounds As RectangleF = path.GetBounds()

                If bounds.Width > 0 AndAlso bounds.Height > 0 Then
                    Dim scale As Single = Convert.ToSingle(Math.Min(size / bounds.Width, size / bounds.Height))
                    Dim offsetX As Single = Convert.ToSingle((size - bounds.Width * scale) / 2)
                    Dim offsetY As Single = Convert.ToSingle((size - bounds.Height * scale) / 2)

                    Using transform As New Matrix()
                        transform.Translate(-bounds.X, -bounds.Y, MatrixOrder.Append)
                        transform.Scale(scale, scale, MatrixOrder.Append)
                        transform.Translate(offsetX, offsetY, MatrixOrder.Append)

                        path.Transform(transform)
                    End Using

                    graphics.FillPath(brush, path)
                End If
            End Using

            Return image
        Catch
            image.Dispose()
            Throw
        End Try
    End Function

End Class
