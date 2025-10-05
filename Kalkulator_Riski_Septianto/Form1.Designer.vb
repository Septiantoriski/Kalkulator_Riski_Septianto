<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        txtdisplay = New TextBox()
        btnc = New Button()
        btnbackspace = New Button()
        btnkurang = New Button()
        btntambah = New Button()
        btn3 = New Button()
        btn2 = New Button()
        btnkali = New Button()
        btn6 = New Button()
        btn5 = New Button()
        btnbagi = New Button()
        btn9 = New Button()
        btn8 = New Button()
        btnhasil = New Button()
        btn1 = New Button()
        btn4 = New Button()
        btn7 = New Button()
        btn0 = New Button()
        SuspendLayout()
        ' 
        ' txtdisplay
        ' 
        txtdisplay.Font = New Font("Segoe UI", 16F)
        txtdisplay.ForeColor = Color.Black
        txtdisplay.Location = New Point(11, 9)
        txtdisplay.Multiline = True
        txtdisplay.Name = "txtdisplay"
        txtdisplay.Size = New Size(243, 36)
        txtdisplay.TabIndex = 0
        ' 
        ' btnc
        ' 
        btnc.BackColor = SystemColors.ButtonHighlight
        btnc.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnc.Location = New Point(74, 51)
        btnc.Name = "btnc"
        btnc.Size = New Size(55, 46)
        btnc.TabIndex = 2
        btnc.Text = "C"
        btnc.UseVisualStyleBackColor = False
        ' 
        ' btnbackspace
        ' 
        btnbackspace.BackColor = SystemColors.ButtonHighlight
        btnbackspace.BackgroundImage = CType(resources.GetObject("btnbackspace.BackgroundImage"), Image)
        btnbackspace.BackgroundImageLayout = ImageLayout.Zoom
        btnbackspace.Location = New Point(135, 51)
        btnbackspace.Name = "btnbackspace"
        btnbackspace.Size = New Size(55, 46)
        btnbackspace.TabIndex = 3
        btnbackspace.UseVisualStyleBackColor = False
        ' 
        ' btnkurang
        ' 
        btnkurang.BackColor = SystemColors.ButtonHighlight
        btnkurang.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnkurang.Location = New Point(199, 51)
        btnkurang.Name = "btnkurang"
        btnkurang.Size = New Size(55, 46)
        btnkurang.TabIndex = 4
        btnkurang.Text = "-"
        btnkurang.UseVisualStyleBackColor = False
        ' 
        ' btntambah
        ' 
        btntambah.BackColor = SystemColors.ButtonHighlight
        btntambah.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btntambah.Location = New Point(198, 103)
        btntambah.Name = "btntambah"
        btntambah.Size = New Size(55, 46)
        btntambah.TabIndex = 7
        btntambah.Text = "+"
        btntambah.UseVisualStyleBackColor = False
        ' 
        ' btn3
        ' 
        btn3.BackColor = SystemColors.ButtonHighlight
        btn3.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn3.Location = New Point(134, 103)
        btn3.Name = "btn3"
        btn3.Size = New Size(55, 46)
        btn3.TabIndex = 6
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = False
        ' 
        ' btn2
        ' 
        btn2.BackColor = SystemColors.ButtonHighlight
        btn2.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn2.Location = New Point(73, 103)
        btn2.Name = "btn2"
        btn2.Size = New Size(55, 46)
        btn2.TabIndex = 5
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = False
        ' 
        ' btnkali
        ' 
        btnkali.BackColor = SystemColors.ButtonHighlight
        btnkali.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnkali.Location = New Point(199, 155)
        btnkali.Name = "btnkali"
        btnkali.Size = New Size(55, 46)
        btnkali.TabIndex = 10
        btnkali.Text = "x"
        btnkali.UseVisualStyleBackColor = False
        ' 
        ' btn6
        ' 
        btn6.BackColor = SystemColors.ButtonHighlight
        btn6.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn6.Location = New Point(135, 155)
        btn6.Name = "btn6"
        btn6.Size = New Size(55, 46)
        btn6.TabIndex = 9
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = False
        ' 
        ' btn5
        ' 
        btn5.BackColor = SystemColors.ButtonHighlight
        btn5.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn5.Location = New Point(74, 155)
        btn5.Name = "btn5"
        btn5.Size = New Size(55, 46)
        btn5.TabIndex = 8
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = False
        ' 
        ' btnbagi
        ' 
        btnbagi.BackColor = SystemColors.ButtonHighlight
        btnbagi.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnbagi.Location = New Point(199, 207)
        btnbagi.Name = "btnbagi"
        btnbagi.Size = New Size(55, 46)
        btnbagi.TabIndex = 13
        btnbagi.Text = ":"
        btnbagi.UseVisualStyleBackColor = False
        ' 
        ' btn9
        ' 
        btn9.BackColor = SystemColors.ButtonHighlight
        btn9.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn9.Location = New Point(135, 207)
        btn9.Name = "btn9"
        btn9.Size = New Size(55, 46)
        btn9.TabIndex = 12
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = False
        ' 
        ' btn8
        ' 
        btn8.BackColor = SystemColors.ButtonHighlight
        btn8.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn8.Location = New Point(74, 207)
        btn8.Name = "btn8"
        btn8.Size = New Size(55, 46)
        btn8.TabIndex = 11
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = False
        ' 
        ' btnhasil
        ' 
        btnhasil.BackColor = SystemColors.ButtonHighlight
        btnhasil.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btnhasil.Location = New Point(73, 259)
        btnhasil.Name = "btnhasil"
        btnhasil.Size = New Size(181, 46)
        btnhasil.TabIndex = 16
        btnhasil.Text = "="
        btnhasil.UseVisualStyleBackColor = False
        ' 
        ' btn1
        ' 
        btn1.BackColor = SystemColors.ButtonHighlight
        btn1.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn1.Location = New Point(12, 103)
        btn1.Name = "btn1"
        btn1.Size = New Size(55, 46)
        btn1.TabIndex = 17
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = False
        ' 
        ' btn4
        ' 
        btn4.BackColor = SystemColors.ButtonHighlight
        btn4.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn4.Location = New Point(13, 155)
        btn4.Name = "btn4"
        btn4.Size = New Size(55, 46)
        btn4.TabIndex = 18
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = False
        ' 
        ' btn7
        ' 
        btn7.BackColor = SystemColors.ButtonHighlight
        btn7.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn7.Location = New Point(11, 207)
        btn7.Name = "btn7"
        btn7.Size = New Size(55, 46)
        btn7.TabIndex = 19
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = False
        ' 
        ' btn0
        ' 
        btn0.BackColor = SystemColors.ButtonHighlight
        btn0.Font = New Font("Microsoft Sans Serif", 18F, FontStyle.Bold)
        btn0.Location = New Point(12, 259)
        btn0.Name = "btn0"
        btn0.Size = New Size(55, 46)
        btn0.TabIndex = 20
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Cyan
        ClientSize = New Size(265, 315)
        Controls.Add(btn0)
        Controls.Add(btn7)
        Controls.Add(btn4)
        Controls.Add(btn1)
        Controls.Add(btnhasil)
        Controls.Add(btnbagi)
        Controls.Add(btn9)
        Controls.Add(btn8)
        Controls.Add(btnkali)
        Controls.Add(btn6)
        Controls.Add(btn5)
        Controls.Add(btntambah)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btnkurang)
        Controls.Add(btnbackspace)
        Controls.Add(btnc)
        Controls.Add(txtdisplay)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtdisplay As TextBox
    Friend WithEvents btnc As Button
    Friend WithEvents btnbackspace As Button
    Friend WithEvents btnkurang As Button
    Friend WithEvents btntambah As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btnkali As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btnbagi As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btnhasil As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btn0 As Button

End Class
