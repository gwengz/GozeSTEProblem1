Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Public Class ArtGallery
        Public Property Title As String
        Public Property Artist As String
        Public Property Category As String
        Public Property Price As Decimal
    End Class


    Private artworks As New List(Of ArtGallery)


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbCategory.Items.AddRange(New String() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        cmbCategory.SelectedIndex = 0

        With DataGridView1
            .Columns.Add("Title", "Artwork Title")
            .Columns.Add("Artist", "Artist")
            .Columns.Add("Category", "Category")
            .Columns.Add("Price", "Price")
        End With
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click
        Try
            Dim title As String = txtboxName.Text.Trim()
            Dim artist As String = txtboxTitle.Text.Trim()
            Dim category As String = cmbCategory.SelectedItem.ToString()
            Dim price As Decimal = NumericUpDown1.Value


            If title = "" Or artist = "" Then
                MessageBox.Show("Please enter a valid input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If


            Dim art As New ArtGallery With {
            .Title = title,
            .Artist = artist,
            .Category = category,
            .Price = price
        }
            artworks.Add(art)

            DataGridView1.Rows.Add(art.Title, art.Artist, art.Category, art.Price)

            txtboxName.Clear()
            txtboxTitle.Clear()
            NumericUpDown1.Value = 0
            cmbCategory.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show("Error adding artwork: " & ex.Message)
        End Try
    End Sub


    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyzeExhibit.Click
        Try
            Dim total = artworks.Count
            Dim averagePrice = artworks.Average(Function(a) a.Price)
            Dim highestPrice = artworks.OrderByDescending(Function(a) a.Price).First()
            Dim lowestPrice = artworks.OrderBy(Function(a) a.Price).First()
            Dim category = artworks.GroupBy(Function(a) a.Category).ToDictionary(Function(g) g.Key, Function(g) g.Count())


            Dim result As String = $"Total Artworks: {total}" & vbCrLf &
                               $"Average Price: ₱{averagePrice:N2}" & vbCrLf &
                               $"Highest Priced Artwork: ""{highestPrice.Title}"" by {highestPrice.Artist}" & vbCrLf &
                               $"Lowest Priced Artwork: ""{lowestPrice.Title}"" by {lowestPrice.Artist}" & vbCrLf &
                               $"{vbCrLf}Category Breakdown:" & vbCrLf

            For Each display In category
                result &= $"> {display.Key} – {display.Value}" & vbCrLf
            Next

            MessageBox.Show(result, "Exhibit Analysis", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error analyzing exhibit: " & ex.Message)
        End Try
    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        DataGridView1.Rows.Clear()
        txtboxName.Clear()
        txtboxTitle.Clear()
        NumericUpDown1.Value = 0
        cmbCategory.SelectedIndex = 0
        MessageBox.Show("All data are cleared.", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
