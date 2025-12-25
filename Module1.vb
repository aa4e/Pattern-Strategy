Module Module1

    ''' <summary>
    ''' Паттерн "стратегия" используется для выделения поведения или алгоритма с возможностью его замены в процессе выполнения.
    ''' </summary>
    Sub Main()

        Dim reader As New LogFileReader()

        Dim p As New LogProcessor(reader)
        p.ProcessLogs()

        Console.ReadKey()

    End Sub

End Module
