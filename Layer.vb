Imports System.IO

''' <summary>One geological layer: all files whose last-modified age falls in a band.</summary>
Public Class Layer
    Public ReadOnly Property Name As String
    Public ReadOnly Property MaxDays As Integer
    Public ReadOnly Property Files As New List(Of FileInfo)
    Public Property Bytes As Long

    Public Sub New(name As String, maxDays As Integer)
        Me.Name = name
        Me.MaxDays = maxDays
    End Sub

    ''' <summary>The three extensions that take up the most space in this layer.</summary>
    Public Function TopExtensions() As String
        Dim top = Files.GroupBy(Function(f) If(f.Extension = "", "(none)", f.Extension.ToLowerInvariant())) _
                       .OrderByDescending(Function(g) g.Sum(Function(f) f.Length)) _
                       .Take(3).Select(Function(g) g.Key)
        Return String.Join(" ", top)
    End Function
End Class
