Imports System.IO

Module Program

    Private Const Usage As String =
        "Usage: strata [folder] [--top N] [--md report.md]" & vbLf &
        "  folder      directory to excavate (default: current directory)" & vbLf &
        "  --top N     number of fossils to list (default: 10)" & vbLf &
        "  --md FILE   also write a Markdown report"

    Function Main(args As String()) As Integer
        Console.OutputEncoding = Text.Encoding.UTF8

        Dim root = "."
        Dim top = 10
        Dim md As String = Nothing

        Dim i = 0
        While i < args.Length
            Select Case args(i)
                Case "-h", "--help"
                    Console.WriteLine(Usage)
                    Return 0
                Case "--top"
                    i += 1
                    If i >= args.Length OrElse Not Integer.TryParse(args(i), top) OrElse top < 0 Then
                        Console.Error.WriteLine("--top needs a non-negative number.")
                        Return 2
                    End If
                Case "--md"
                    i += 1
                    If i >= args.Length Then
                        Console.Error.WriteLine("--md needs a file name.")
                        Return 2
                    End If
                    md = args(i)
                Case Else
                    root = args(i)
            End Select
            i += 1
        End While

        If Not Directory.Exists(root) Then
            Console.Error.WriteLine($"Folder not found: {root}")
            Return 1
        End If
        root = Path.GetFullPath(root)

        Dim now = DateTime.Now
        Dim layers = Scanner.Scan(root, now)
        Dim fossils = Scanner.Fossils(layers, now, top)

        Renderer.PrintStrata(root, layers)
        If top > 0 Then Renderer.PrintFossils(root, fossils, now)
        If md IsNot Nothing Then
            Renderer.WriteMarkdown(md, root, layers, fossils, now)
            Console.WriteLine($"  Report written to {md}")
        End If
        Return 0
    End Function

End Module
