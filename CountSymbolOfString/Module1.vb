Module Module1

    Sub Main()
        Console.WriteLine("Input a string")
        Dim strLine = Console.ReadLine()
        Console.WriteLine("Input a symbol")
        Dim c = 0
        Dim chSym = Chr(Console.Read())
        Dim nLen = strLine.Length
        For i = 0 To nLen - 1
            If (strLine(i) = chSym) Then
                c += 1
            End If
        Next
        Dim fltPart = c / nLen * 100.0F
        Console.WriteLine("The symbol ""{0}"" occurs {1} times", chSym, c)
        Console.WriteLine("The symbol ""{0}"" occupies {1}% of the string ""{2}""", chSym, fltPart, strLine)
    End Sub

End Module
