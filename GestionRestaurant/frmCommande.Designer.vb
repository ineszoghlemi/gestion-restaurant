<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCommande
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grPlat = New GroupBox()
        GroupBox1 = New GroupBox()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        RadioButton3 = New RadioButton()
        rdBurger = New RadioButton()
        rdPizza = New RadioButton()
        rdPates = New RadioButton()
        grSupplement = New GroupBox()
        chkDessert = New CheckBox()
        chkFrites = New CheckBox()
        chkFromage = New CheckBox()
        Label1 = New Label()
        listeBoisson = New ListBox()
        Label2 = New Label()
        lblAfficher = New Label()
        btn_commander = New Button()
        btn_annuler = New Button()
        grPlat.SuspendLayout()
        GroupBox1.SuspendLayout()
        grSupplement.SuspendLayout()
        SuspendLayout()
        ' 
        ' grPlat
        ' 
        grPlat.Controls.Add(GroupBox1)
        grPlat.Controls.Add(rdBurger)
        grPlat.Controls.Add(rdPizza)
        grPlat.Controls.Add(rdPates)
        grPlat.Font = New Font("Harlow Solid Italic", 18F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        grPlat.Location = New Point(28, 31)
        grPlat.Name = "grPlat"
        grPlat.Size = New Size(313, 196)
        grPlat.TabIndex = 0
        grPlat.TabStop = False
        grPlat.Text = "Choix du plat"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(RadioButton1)
        GroupBox1.Controls.Add(RadioButton2)
        GroupBox1.Controls.Add(RadioButton3)
        GroupBox1.Font = New Font("Goudy Old Style", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(341, 144)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(256, 217)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        GroupBox1.Text = "Choix du plat"
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(35, 153)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(100, 38)
        RadioButton1.TabIndex = 2
        RadioButton1.TabStop = True
        RadioButton1.Text = "Pates"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(35, 101)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(121, 38)
        RadioButton2.TabIndex = 1
        RadioButton2.TabStop = True
        RadioButton2.Text = "Burger"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton3
        ' 
        RadioButton3.AutoSize = True
        RadioButton3.Location = New Point(35, 47)
        RadioButton3.Name = "RadioButton3"
        RadioButton3.Size = New Size(97, 38)
        RadioButton3.TabIndex = 0
        RadioButton3.TabStop = True
        RadioButton3.Text = "Pizza"
        RadioButton3.UseVisualStyleBackColor = True
        ' 
        ' rdBurger
        ' 
        rdBurger.AutoSize = True
        rdBurger.Location = New Point(35, 153)
        rdBurger.Name = "rdBurger"
        rdBurger.Size = New Size(107, 42)
        rdBurger.TabIndex = 2
        rdBurger.TabStop = True
        rdBurger.Text = "Pates"
        rdBurger.UseVisualStyleBackColor = True
        ' 
        ' rdPizza
        ' 
        rdPizza.AutoSize = True
        rdPizza.Location = New Point(35, 101)
        rdPizza.Name = "rdPizza"
        rdPizza.Size = New Size(127, 42)
        rdPizza.TabIndex = 1
        rdPizza.TabStop = True
        rdPizza.Text = "Burger"
        rdPizza.UseVisualStyleBackColor = True
        ' 
        ' rdPates
        ' 
        rdPates.AutoSize = True
        rdPates.Location = New Point(35, 47)
        rdPates.Name = "rdPates"
        rdPates.Size = New Size(108, 42)
        rdPates.TabIndex = 0
        rdPates.TabStop = True
        rdPates.Text = "Pizza"
        rdPates.UseVisualStyleBackColor = True
        ' 
        ' grSupplement
        ' 
        grSupplement.Controls.Add(chkDessert)
        grSupplement.Controls.Add(chkFrites)
        grSupplement.Controls.Add(chkFromage)
        grSupplement.Font = New Font("Harlow Solid Italic", 18F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        grSupplement.Location = New Point(33, 253)
        grSupplement.Name = "grSupplement"
        grSupplement.Size = New Size(258, 196)
        grSupplement.TabIndex = 1
        grSupplement.TabStop = False
        grSupplement.Text = "supplement"
        ' 
        ' chkDessert
        ' 
        chkDessert.AutoSize = True
        chkDessert.Location = New Point(37, 128)
        chkDessert.Name = "chkDessert"
        chkDessert.Size = New Size(131, 42)
        chkDessert.TabIndex = 2
        chkDessert.Text = "Dessert"
        chkDessert.UseVisualStyleBackColor = True
        ' 
        ' chkFrites
        ' 
        chkFrites.AutoSize = True
        chkFrites.Location = New Point(37, 87)
        chkFrites.Name = "chkFrites"
        chkFrites.Size = New Size(114, 42)
        chkFrites.TabIndex = 1
        chkFrites.Text = "Frites"
        chkFrites.UseVisualStyleBackColor = True
        ' 
        ' chkFromage
        ' 
        chkFromage.AutoSize = True
        chkFromage.Location = New Point(37, 44)
        chkFromage.Name = "chkFromage"
        chkFromage.Size = New Size(148, 42)
        chkFromage.TabIndex = 0
        chkFromage.Text = "Fromage"
        chkFromage.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Harlow Solid Italic", 16.2F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(369, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(113, 35)
        Label1.TabIndex = 2
        Label1.Text = "Boissoin"
        ' 
        ' listeBoisson
        ' 
        listeBoisson.Font = New Font("High Tower Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        listeBoisson.FormattingEnabled = True
        listeBoisson.ItemHeight = 21
        listeBoisson.Location = New Point(511, 46)
        listeBoisson.Name = "listeBoisson"
        listeBoisson.Size = New Size(261, 25)
        listeBoisson.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Harlow Solid Italic", 16.2F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Firebrick
        Label2.Location = New Point(369, 160)
        Label2.Name = "Label2"
        Label2.Size = New Size(91, 35)
        Label2.TabIndex = 4
        Label2.Text = "facture"
        ' 
        ' lblAfficher
        ' 
        lblAfficher.AutoSize = True
        lblAfficher.Font = New Font("Harlow Solid Italic", 16.2F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblAfficher.Location = New Point(506, 160)
        lblAfficher.Name = "lblAfficher"
        lblAfficher.Size = New Size(0, 35)
        lblAfficher.TabIndex = 5
        ' 
        ' btn_commander
        ' 
        btn_commander.Font = New Font("Harlow Solid Italic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btn_commander.Location = New Point(390, 297)
        btn_commander.Name = "btn_commander"
        btn_commander.Size = New Size(135, 60)
        btn_commander.TabIndex = 6
        btn_commander.Text = "Commander"
        btn_commander.UseVisualStyleBackColor = True
        ' 
        ' btn_annuler
        ' 
        btn_annuler.Font = New Font("Harlow Solid Italic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btn_annuler.Location = New Point(567, 297)
        btn_annuler.Name = "btn_annuler"
        btn_annuler.Size = New Size(135, 60)
        btn_annuler.TabIndex = 7
        btn_annuler.Text = "Annuler"
        btn_annuler.UseVisualStyleBackColor = True
        ' 
        ' frmCommande
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btn_annuler)
        Controls.Add(btn_commander)
        Controls.Add(lblAfficher)
        Controls.Add(Label2)
        Controls.Add(listeBoisson)
        Controls.Add(Label1)
        Controls.Add(grSupplement)
        Controls.Add(grPlat)
        Name = "frmCommande"
        Text = "Form1"
        grPlat.ResumeLayout(False)
        grPlat.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        grSupplement.ResumeLayout(False)
        grSupplement.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grPlat As GroupBox
    Friend WithEvents rdBurger As RadioButton
    Friend WithEvents rdPizza As RadioButton
    Friend WithEvents rdPates As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents RadioButton3 As RadioButton
    Friend WithEvents grSupplement As GroupBox
    Friend WithEvents chkDessert As CheckBox
    Friend WithEvents chkFrites As CheckBox
    Friend WithEvents chkFromage As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents listeBoisson As ListBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblAfficher As Label
    Friend WithEvents btn_commander As Button
    Friend WithEvents btn_annuler As Button

End Class
