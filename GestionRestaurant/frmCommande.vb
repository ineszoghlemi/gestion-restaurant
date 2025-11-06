Public Class frmCommande
    Dim prix As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listeBoisson.Items.Add("Café")
        listeBoisson.Items.Add("Jus d'orange")
        listeBoisson.Items.Add("Eau minérale")
        listeBoisson.Items.Add("citronade")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_commander.Click
        Dim commande As String
        If rdPizza.Checked Then
            commande = "Pizza"
            prix = 10
        ElseIf rdBurger.Checked Then
            commande = "Burger"
            prix = 8
        Else
            commande = "Pates"
            prix = 15
        End If
        For Each ctrl In grSupplement.Controls
            If ctrl.Checked Then
                commande = commande + " " + ctrl.text
                If ctrl.Text = "Fromage" Then
                    prix = prix + 2
                ElseIf ctrl.Text = "Frites" Then
                    prix = prix + 2
                ElseIf ctrl.Text = "Dessert" Then
                    prix = prix + 4
                End If

            End If
        Next

        commande = commande & " " & listeBoisson.SelectedItem
        prix = prix + 10


        lblAfficher.Text = commande + " " & "Total: " & prix
    End Sub
End Class
