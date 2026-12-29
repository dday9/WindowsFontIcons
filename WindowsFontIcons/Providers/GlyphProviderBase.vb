Namespace Providers

	''' <summary>
	''' Provides a base implementation of <see cref="IGlyphProvider"/>
	''' using an indexed array of Unicode code points.
	''' </summary>
	''' <remarks>
	''' Each element in the code point array corresponds to the numeric value
	''' of a member of the <see cref="Glyph"/> enumeration.
	''' A code point value of -1 indicates that the corresponding glyph
	''' is not supported by the provider.
	''' </remarks>
	Public MustInherit Class GlyphProviderBase
		Implements IGlyphProvider

		Private ReadOnly _codePoints As Integer()
		Private ReadOnly _fontFamilyName As String

		''' <summary>
		''' Initializes a new instance of the <see cref="GlyphProviderBase"/> class.
		''' </summary>
		''' <param name="fontFamilyName">
		''' The name of the font family associated with the provider.
		''' </param>
		''' <param name="codePoints">
		''' An array of Unicode code points indexed by the numeric values
		''' of the <see cref="Glyph"/> enumeration.
		''' Unsupported glyphs must be represented by a value of -1.
		''' </param>
		''' <exception cref="ArgumentNullException">
		''' <paramref name="fontFamilyName"/> or <paramref name="codePoints"/>
		''' is <c>Nothing</c>.
		''' </exception>
		''' <exception cref="ArgumentException">
		''' <paramref name="fontFamilyName"/> is empty or consists only of whitespace.
		''' </exception>
		''' <remarks>
		''' The supplied code point array is retained by reference and should
		''' not be modified after initialization.
		''' </remarks>
		Protected Sub New(fontFamilyName As String, codePoints As Integer())
			ArgumentException.ThrowIfNullOrWhiteSpace(fontFamilyName)
			ArgumentNullException.ThrowIfNull(codePoints)

			_codePoints = codePoints
			_fontFamilyName = fontFamilyName
		End Sub

		''' <summary>
		''' Gets the Unicode code point associated with the specified glyph.
		''' </summary>
		''' <param name="glyph">The font-independent glyph to look up.</param>
		''' <returns>The Unicode code point corresponding to the specified glyph.</returns>
		''' <exception cref="ArgumentOutOfRangeException">
		''' The numeric value of <paramref name="glyph"/> is outside the bounds
		''' of the provider's code point array.
		''' </exception>
		''' <exception cref="NotSupportedException">
		''' The specified glyph is not supported by the provider.
		''' </exception>
		Public Function GetCodePoint(glyph As Glyph) As Integer Implements IGlyphProvider.GetCodePoint
			Dim index As Integer = Convert.ToInt32(glyph)
			If (index < 0 OrElse index >= _codePoints.Length) Then
				Throw New ArgumentOutOfRangeException(NameOf(glyph))
			End If

			Dim codePoint As Integer = _codePoints(index)
			If (codePoint = -1) Then
				Throw New NotSupportedException($"The glyph '{glyph}' is not supported by {_fontFamilyName}.")
			End If

			Return codePoint
		End Function

		''' <summary>
		''' Gets the name of the font family associated with the provider.
		''' </summary>
		''' <returns>The name of the font family supplied during initialization.</returns>
		Public Function GetFontFamilyName() As String Implements IGlyphProvider.GetFontFamilyName
			Return _fontFamilyName
		End Function

	End Class

End Namespace