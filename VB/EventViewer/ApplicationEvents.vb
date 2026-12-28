Namespace My

    Partial Friend Class MyApplication

        ' Windows Forms on .NET Framework only scales forms for their monitor if visual styles are enabled before the application framework starts.
        Shared Sub New()
            System.Windows.Forms.Application.EnableVisualStyles()
        End Sub

    End Class

End Namespace
