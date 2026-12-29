Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
    Partial Friend Class MyApplication

        Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
            If (SystemFonts.MessageBoxFont IsNot Nothing) Then
                e.Font = SystemFonts.MessageBoxFont
            End If

            e.ColorMode = SystemColorMode.System
            e.HighDpiMode = HighDpiMode.PerMonitorV2
        End Sub

    End Class
End Namespace
