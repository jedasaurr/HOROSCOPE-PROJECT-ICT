Public Class Form4
    Function GetCompatibility(sign1 As String, sign2 As String) As String
        Dim compatibilityRules As New Dictionary(Of String, String()) From {
    {"Aries", New String() {"Gemini", "Leo", "Sagittarius"}},
    {"Taurus", New String() {"Cancer", "Virgo", "Capricorn"}},
    {"Gemini", New String() {"Aries", "Leo", "Libra"}},
    {"Cancer", New String() {"Taurus", "Scorpio", "Pisces"}},
    {"Leo", New String() {"Aries", "Gemini", "Sagittarius"}},
    {"Virgo", New String() {"Taurus", "Capricorn", "Scorpio"}},
    {"Libra", New String() {"Gemini", "Sagittarius", "Aquarius"}},
    {"Scorpio", New String() {"Cancer", "Virgo", "Pisces"}},
    {"Sagittarius", New String() {"Aries", "Leo", "Libra"}},
    {"Capricorn", New String() {"Taurus", "Virgo", "Scorpio"}},
    {"Aquarius", New String() {"Libra", "Sagittarius", "Gemini"}},
    {"Pisces", New String() {"Cancer", "Scorpio", "Taurus"}}
}

        If compatibilityRules(sign1).Contains(sign2) Then
            Return "Highly Compatible"
        ElseIf sign1 = sign2 Then
            Return "Very Compatible"
        Else
            Return "Less Compatible"
        End If
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form3.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form2.Show()
        Me.Hide()
    End Sub
End Class