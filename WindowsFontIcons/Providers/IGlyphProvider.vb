Namespace Providers

    ''' <summary>
    ''' Defines the contract for a provider that maps font-independent glyphs
    ''' to Unicode code points within a specific icon font.
    ''' </summary>
    ''' <remarks>
    ''' Implement this interface to extend the library with additional icon fonts.
    ''' </remarks>
    Public Interface IGlyphProvider

        ''' <summary>
        ''' Gets the Unicode code point associated with the specified glyph.
        ''' </summary>
        ''' <param name="glyph">The font-independent glyph to look up.</param>
        ''' <returns>
        ''' The Unicode code point corresponding to <paramref name="glyph"/>
        ''' within the provider's font family.
        ''' </returns>
        ''' <exception cref="ArgumentOutOfRangeException">
        ''' <paramref name="glyph"/> is outside the provider's mapping.
        ''' </exception>
        ''' <exception cref="NotSupportedException">
        ''' The provider does not support <paramref name="glyph"/>.
        ''' </exception>
        Function GetCodePoint(glyph As Glyph) As Integer

        ''' <summary>
        ''' Gets the name of the font family associated with the provider.
        ''' </summary>
        ''' <returns>The name of the font family.</returns>
        Function GetFontFamilyName() As String

    End Interface

End Namespace