
''' <summary>
''' Контекст, в котором работает стратегия.
''' </summary>
Public Class LogProcessor

    ''' <summary>
    ''' Стратегия.
    ''' </summary>
    Private Reader As ILogReader

    ''' <summary>
    ''' Передаём конкретную стратегию.
    ''' </summary>
    ''' <param name="reader">Сюда передаётся конкретная стратегия. Передача стратегии м/б реализована по-другому.</param>
    Public Sub New(reader As ILogReader)
        Me.Reader = reader
    End Sub

    ''' <summary>
    ''' Реализация стратегии.
    ''' </summary>
    Public Sub ProcessLogs()
        Dim log = Reader.Read()
    End Sub

End Class