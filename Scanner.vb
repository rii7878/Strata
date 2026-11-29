Imports System.IO

Public Module Scanner

    Public Function BuildLayers() As List(Of Layer)
        Return New List(Of Layer) From {
            New Layer("Last 7 days", 7),
            New Layer("Last 30 days", 30),
            New Layer("Last 90 days", 90),
            New Layer("Last year", 365),
            New Layer("Last 3 years", 1095),
            New Layer("Bedrock (older)", Integer.MaxValue)
        }
    End Function

    ''' <summary>Walks the tree and drops every file into the layer matching its age.</summary>
    Public Function Scan(root As String, now As DateTime) As List(Of Layer)
        Dim layers = BuildLayers()
        Dim opts As New EnumerationOptions With {
            .RecurseSubdirectories = True,
            .IgnoreInaccessible = True,
            .AttributesToSkip = FileAttributes.ReparsePoint Or FileAttributes.System
        }
        For Each path In Directory.EnumerateFiles(root, "*", opts)
            Try
                Dim f As New FileInfo(path)
                Dim ageDays = (now - f.LastWriteTime).TotalDays
                Dim layer = layers.First(Function(l) ageDays <= l.MaxDays)
                layer.Files.Add(f)
                layer.Bytes += f.Length
            Catch ex As IOException
                ' File vanished or is locked mid-scan: skip it.
            Catch ex As UnauthorizedAccessException
            End Try
        Next
        Return layers
    End Function

    ''' <summary>Fossils: files that are both big and old, ranked by size x age.</summary>
    Public Function Fossils(layers As List(Of Layer), now As DateTime, count As Integer) As List(Of FileInfo)
        Return layers.SelectMany(Function(l) l.Files) _
                     .OrderByDescending(Function(f) CDbl(f.Length) * Math.Max(1.0, (now - f.LastWriteTime).TotalDays)) _
                     .Take(count).ToList()
    End Function

End Module
