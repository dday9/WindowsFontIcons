Imports System.Drawing
Imports System.Drawing.Text
Imports WindowsFontIcons.Providers

''' <summary>
''' Provides methods for selecting an appropriate glyph provider based on the installed Windows icon fonts.
''' </summary>
Public Module GlyphProviderFactory

    ''' <summary>
    ''' Creates a glyph provider using the first supported icon font installed on the system.
    ''' </summary>
    ''' <returns>
    ''' An <see cref="IGlyphProvider"/> associated with an installed Windows icon font.
    ''' </returns>
    ''' <exception cref="NotSupportedException">
    ''' None of the supported Windows icon fonts are installed on the system.
    ''' </exception>
    ''' <remarks>
    ''' Fonts are evaluated in the following order of preference:
    ''' <list type="number">
    '''     <item>
    '''         <description>Segoe Fluent Icons</description>
    '''     </item>
    '''     <item>
    '''         <description>Segoe MDL2 Assets</description>
    '''     </item>
    '''     <item>
    '''         <description>Segoe UI Symbol</description>
    '''     </item>
    ''' </list>
    ''' Font availability is determined by the installed font families rather than the Windows version.
    ''' </remarks>
    Public Function CreateDefault() As IGlyphProvider
        Dim fontNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        Using fonts As New InstalledFontCollection()
            For Each family As FontFamily In fonts.Families
                Using family
                    fontNames.Add(family.Name)
                End Using
            Next
        End Using

        If (fontNames.Contains(SegoeFluentIconsGlyphProvider.FontName)) Then
            Return New SegoeFluentIconsGlyphProvider()
        End If

        If (fontNames.Contains(SegoeMDL2AssetsGlyphProvider.FontName)) Then
            Return New SegoeMDL2AssetsGlyphProvider()
        End If

        If (fontNames.Contains(SegoeUISymbolGlyphProvider.FontName)) Then
            Return New SegoeUISymbolGlyphProvider()
        End If

        Throw New NotSupportedException("No supported icon font is installed.")
    End Function

End Module