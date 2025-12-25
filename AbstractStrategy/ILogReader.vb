
''' <summary>
''' Является абстрактной стратегией - определяет интерфейс алгоритма/поведение.
''' </summary>
Public Interface ILogReader

    Function Read() As List(Of LogEntry)

End Interface