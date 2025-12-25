Public Class LogFileReader
    Implements ILogReader

    Public Function Read() As List(Of LogEntry) Implements ILogReader.Read
        Return New List(Of LogEntry) From {
            New LogEntry(1, "1"),
            New LogEntry(1, "2"),
            New LogEntry(1, "3")
        }
    End Function

End Class