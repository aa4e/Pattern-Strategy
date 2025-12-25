Public Class LogEntry

    Public Sub New(severity As Integer, msg As String)
        DateTime = DateTime.Now
        Me.Severity = severity
        Me.Message = msg
    End Sub

    Public ReadOnly Property DateTime As Date
    Public ReadOnly Property Severity As Integer
    Public ReadOnly Property Message As String

End Class