Imports WindowsFontIcons.Providers

Friend NotInheritable Class ProviderOption

    Private ReadOnly _displayName As String

    Public ReadOnly Property Provider As IGlyphProvider

    Public Sub New(provider As IGlyphProvider, displayName As String)
        Me.Provider = provider
        _displayName = displayName
    End Sub

    Public Overrides Function ToString() As String
        Return _displayName
    End Function

End Class
