Imports System.Drawing.Text

Public Class Form3
    Private ReadOnly lblResult As Object

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form4.Show()
        Me.Hide()
    End Sub

    Private Sub CheckZodiac_Click(sender As Object, e As EventArgs) Handles CheckZodiac.Click
        Dim dateandtime As Object = DateTimePicker1.Value
        Select Case True
            Case dateandtime >= New DateTime(dateandtime.year, 3, 21) AndAlso dateandtime <= New DateTime(dateandtime.year, 4, 19)
                MessageBox.Show("You are an ARIES, Aries is bold, energetic, and always ready to jump into action. They love challenges and hate waiting, preferring to lead rather than follow. Their fiery spirit gives them courage and a competitive edge, and they often inspire others with their confidence. Aries can be impulsive, but their passion makes them unstoppable when they truly care about something.")
            Case dateandtime >= New DateTime(dateandtime.year, 4, 20) AndAlso dateandtime <= New DateTime(dateandtime.year, 5, 20)
                MessageBox.Show("You are a TAURUS, Taurus is steady, loyal, and grounded. They value stability, comfort, and anything that feels safe or familiar. Patient and reliable, they rarely rush into things without thinking. Taurus has a strong appreciation for beauty, nature, and good food. They may be stubborn at times, but that stubbornness also gives them amazing determination.")
            Case dateandtime >= New DateTime(dateandtime.year, 5, 21) AndAlso dateandtime <= New DateTime(dateandtime.year, 6, 20)
                MessageBox.Show("You are a GEMINI, Gemini is curious, clever, and full of ideas. They enjoy conversations, learning new things, and exploring different sides of life. Their quick mind helps them adapt easily to any situation. Gemini can seem unpredictable, but their flexibility is one of their greatest strengths. They bring humor, energy, and fresh perspectives wherever they go.")
            Case dateandtime >= New DateTime(dateandtime.year, 6, 21) AndAlso dateandtime <= New DateTime(dateandtime.year, 7, 22)
                MessageBox.Show("You are a CANCER, Cancer is emotional, intuitive, and deeply caring. They value family, loyalty, and emotional safety more than anything. Sensitive to the mood of others, they often act as the heart of a group. Cancers may retreat into their shell when hurt, but they show incredible strength when protecting the people they love. They are nurturing and empathetic by nature.")
            Case dateandtime >= New DateTime(dateandtime.year, 7, 23) AndAlso dateandtime <= New DateTime(dateandtime.year, 8, 22)
                MessageBox.Show("You are a LEO, Leo is confident, charismatic, and generous. They love to express themselves and naturally draw attention with their warm personality. Leos enjoy uplifting others and bringing joy to the people around them. They take pride in their achievements and strive to shine in everything they do. Sometimes dramatic, but always with a big heart and noble intentions.")
            Case dateandtime >= New DateTime(dateandtime.year, 8, 23) AndAlso dateandtime <= New DateTime(dateandtime.year, 9, 22)
                MessageBox.Show("You are a VIRGO, Virgo is organized, thoughtful, and analytical. They pay attention to details and prefer doing things with care and precision. Their practical mindset helps them solve problems efficiently. Virgos may worry too much, but only because they want everything to be the best it can be. They are dependable, hardworking, and always willing to help others improve.")
            Case dateandtime >= New DateTime(dateandtime.year, 9, 23) AndAlso dateandtime <= New DateTime(dateandtime.year, 10, 22)
                MessageBox.Show("You are a LIBRA, Libra is charming, fair-minded, and peaceful. They value harmony and try to avoid conflict whenever possible. Libras have a natural gift for understanding different perspectives, making them excellent mediators. They appreciate beauty, balance, and meaningful connections. Sometimes indecisive, but only because they want the best possible outcome for everyone.")
            Case dateandtime >= New DateTime(dateandtime.year, 10, 23) AndAlso dateandtime <= New DateTime(dateandtime.year, 11, 21)
                MessageBox.Show("You are a SCORPIO, Scorpio is intense, loyal, and emotionally powerful. They see beneath the surface and often notice what others miss. Their passion makes them incredibly dedicated to the people they love. Scorpios prefer depth over superficial things and value honesty and trust. Mysterious and determined, they can handle challenges that others might avoid.")
            Case dateandtime >= New DateTime(dateandtime.year, 11, 22) AndAlso dateandtime <= New DateTime(dateandtime.year, 12, 21)
                MessageBox.Show("You are a SAGITTARIUS, Sagittarius is adventurous, optimistic, and always seeking meaning. They crave freedom—both physically and mentally—and love exploring new places, ideas, and experiences. Their honesty can be blunt, but it comes from a genuine desire for truth. Sagittarius brings excitement, laughter, and big dreams wherever they go.")
            Case dateandtime >= New DateTime(dateandtime.year, 12, 22) AndAlso dateandtime <= New DateTime(dateandtime.year, 1, 19)
                MessageBox.Show("You are a CAPRICORN, Capricorn is disciplined, responsible, and highly ambitious. They think long-term and work steadily toward their goals. Practical and mature, they handle life’s challenges with patience and strategy. Capricorns may seem serious, but they have a dry sense of humor and a strong sense of loyalty. They embody determination and reliability.")
            Case dateandtime >= New DateTime(dateandtime.year, 1, 20) AndAlso dateandtime <= New DateTime(dateandtime.year, 2, 19)
                MessageBox.Show("You are a PISCES, Pisces is gentle, artistic, and deeply empathetic. They feel emotions intensely—both their own and the emotions of others. Their imagination is rich, making them creative and intuitive. Pisces prefers peace and dreams over conflict, and they often understand people in a way that’s almost instinctive. Kind-hearted and compassionate, they bring softness to any environment.")
            Case Else
                MessageBox.Show("IS YOU AN ALIEN OR SOMETHING MATE?")
        End Select
    End Sub
End Class
