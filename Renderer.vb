Imports System.IO
Imports System.Text

Public Module Renderer

    ' Young soil to old rock.
    Private ReadOnly Colors As ConsoleColor() = {
        ConsoleColor.Green, ConsoleColor.DarkGreen, ConsoleColor.Yellow,
        ConsoleColor.DarkYellow, ConsoleColor.DarkRed, ConsoleColor.DarkGray
    }
    Private Const BarWidth As Integer = 32

    Public Sub PrintStrata(root As String, layers As List(Of Layer))
        Dim total = Math.Max(1L, layers.Sum(Function(l) l.Bytes))
        Console.WriteLine()
        Console.WriteLine($"  Excavating {root}")
        Console.WriteLine($"  {layers.Sum(Function(l) l.Files.Count):N0} files, {Format.Size(total)} in total")
        Console.WriteLine()

        For i = 0 To layers.Count - 1
            Dim l = layers(i)
            Dim filled = CInt(Math.Round(BarWidth * l.Bytes / total))
            If l.Bytes > 0 AndAlso filled = 0 Then filled = 1

            Console.Write($"  {l.Name,-16}")
            Console.ForegroundColor = Colors(i)
            Console.Write(New String("█"c, filled))
            Console.ForegroundColor = ConsoleColor.DarkGray
            Console.Write(New String("░"c, BarWidth - filled))
            Console.ResetColor()
            Console.WriteLine($"  {Format.Size(l.Bytes),9}  {l.Files.Count,7:N0} files  {l.TopExtensions()}")
        Next
    End Sub

    Public Sub PrintFossils(root As String, fossils As List(Of FileInfo), now As DateTime)
        Console.WriteLine()
        Console.WriteLine("  Fossils (big and old, safest candidates to clean up)")
        Console.WriteLine()
        For Each f In fossils
            Console.WriteLine($"  {Format.Size(f.Length),9}  {Format.Age(f.LastWriteTime, now),-12}  {Path.GetRelativePath(root, f.FullName)}")
        Next
        Console.WriteLine()
    End Sub

    Public Sub WriteMarkdown(file As String, root As String, layers As List(Of Layer), fossils As List(Of FileInfo), now As DateTime)
        Dim sb As New StringBuilder()
        sb.AppendLine($"# Strata report: {root}")
        sb.AppendLine($"Generated {now:yyyy-MM-dd HH:mm}")
        sb.AppendLine()
        sb.AppendLine("| Layer | Size | Files | Top types |")
        sb.AppendLine("|---|---:|---:|---|")
        For Each l In layers
            sb.AppendLine($"| {l.Name} | {Format.Size(l.Bytes)} | {l.Files.Count:N0} | {l.TopExtensions()} |")
        Next
        sb.AppendLine()
        sb.AppendLine("## Fossils")
        For Each f In fossils
            sb.AppendLine($"- `{Path.GetRelativePath(root, f.FullName)}`: {Format.Size(f.Length)}, {Format.Age(f.LastWriteTime, now)}")
        Next
        File.WriteAllText(file, sb.ToString())
    End Sub

End Module
