<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        pnlDashboard = New Panel()
        Panel2 = New Panel()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        pnlDashboard.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlDashboard
        ' 
        pnlDashboard.BackColor = Color.DarkRed
        pnlDashboard.Controls.Add(Button4)
        pnlDashboard.Controls.Add(Button3)
        pnlDashboard.Controls.Add(Button2)
        pnlDashboard.Controls.Add(Button1)
        pnlDashboard.Dock = DockStyle.Left
        pnlDashboard.Location = New Point(0, 0)
        pnlDashboard.Name = "pnlDashboard"
        pnlDashboard.Size = New Size(200, 451)
        pnlDashboard.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(200, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(665, 31)
        Panel2.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.DarkRed
        Button1.Enabled = False
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Gabriola", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.Control
        Button1.Image = My.Resources.Resources.food
        Button1.ImageAlign = ContentAlignment.MiddleLeft
        Button1.Location = New Point(3, 50)
        Button1.Name = "Button1"
        Button1.Size = New Size(194, 56)
        Button1.TabIndex = 0
        Button1.Text = "Makanan"
        Button1.TextAlign = ContentAlignment.TopLeft
        Button1.TextImageRelation = TextImageRelation.ImageBeforeText
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.DarkRed
        Button2.Enabled = False
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Gabriola", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = SystemColors.Control
        Button2.Location = New Point(0, 128)
        Button2.Name = "Button2"
        Button2.Size = New Size(200, 56)
        Button2.TabIndex = 1
        Button2.Text = "Makanan"
        Button2.TextAlign = ContentAlignment.TopLeft
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.DarkRed
        Button3.Enabled = False
        Button3.FlatAppearance.BorderSize = 0
        Button3.FlatStyle = FlatStyle.Flat
        Button3.Font = New Font("Gabriola", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button3.ForeColor = SystemColors.Control
        Button3.Location = New Point(3, 207)
        Button3.Name = "Button3"
        Button3.Size = New Size(197, 56)
        Button3.TabIndex = 2
        Button3.Text = "Makanan"
        Button3.TextAlign = ContentAlignment.TopLeft
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.DarkRed
        Button4.Enabled = False
        Button4.FlatAppearance.BorderSize = 0
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Gabriola", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button4.ForeColor = SystemColors.Control
        Button4.Location = New Point(0, 281)
        Button4.Name = "Button4"
        Button4.Size = New Size(197, 56)
        Button4.TabIndex = 2
        Button4.Text = "Makanan"
        Button4.TextAlign = ContentAlignment.TopLeft
        Button4.UseVisualStyleBackColor = False
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(865, 451)
        Controls.Add(Panel2)
        Controls.Add(pnlDashboard)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmMain"
        Text = "Form1"
        pnlDashboard.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button

End Class
