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
        components = New ComponentModel.Container()
        lblJudul = New Label()
        lblLayanan = New Label()
        btnTambah = New Button()
        btnTransaksiBaru = New Button()
        cboLayanan = New ComboBox()
        TextBox1 = New TextBox()
        Label1 = New Label()
        lblJumlah = New Label()
        DataGridView1 = New DataGridView()
        hdr = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        lblTotalBayar = New Label()
        ErrorProvider1 = New ErrorProvider(components)
        BindingSource1 = New BindingSource(components)
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblJudul
        ' 
        lblJudul.AutoSize = True
        lblJudul.Location = New Point(13, 18)
        lblJudul.Margin = New Padding(4, 0, 4, 0)
        lblJudul.Name = "lblJudul"
        lblJudul.Size = New Size(127, 20)
        lblJudul.TabIndex = 0
        lblJudul.Text = "Kasir Fotokopi"
        ' 
        ' lblLayanan
        ' 
        lblLayanan.AutoSize = True
        lblLayanan.Location = New Point(13, 115)
        lblLayanan.Name = "lblLayanan"
        lblLayanan.Size = New Size(77, 20)
        lblLayanan.TabIndex = 1
        lblLayanan.Text = "Layanan"
        ' 
        ' btnTambah
        ' 
        btnTambah.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTambah.Location = New Point(489, 115)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(94, 29)
        btnTambah.TabIndex = 3
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnTransaksiBaru
        ' 
        btnTransaksiBaru.Font = New Font("Times New Roman", 7.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnTransaksiBaru.Location = New Point(624, 115)
        btnTransaksiBaru.Name = "btnTransaksiBaru"
        btnTransaksiBaru.Size = New Size(110, 29)
        btnTransaksiBaru.TabIndex = 4
        btnTransaksiBaru.Text = "Transaksi Baru"
        btnTransaksiBaru.UseVisualStyleBackColor = True
        ' 
        ' cboLayanan
        ' 
        cboLayanan.FormattingEnabled = True
        cboLayanan.Items.AddRange(New Object() {"Fotokopi", "Print Hitam Putih", "Print Warna", "Jilid"})
        cboLayanan.Location = New Point(129, 116)
        cboLayanan.Name = "cboLayanan"
        cboLayanan.Size = New Size(220, 28)
        cboLayanan.TabIndex = 5
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(129, 167)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 28)
        TextBox1.TabIndex = 6
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(62, 20)
        Label1.TabIndex = 7
        Label1.Text = "Label1"
        ' 
        ' lblJumlah
        ' 
        lblJumlah.AutoSize = True
        lblJumlah.Font = New Font("Times New Roman", 8F, FontStyle.Bold)
        lblJumlah.Location = New Point(12, 174)
        lblJumlah.Name = "lblJumlah"
        lblJumlah.Size = New Size(111, 17)
        lblJumlah.TabIndex = 8
        lblJumlah.Text = "Jumlah (lembar)"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {hdr, Column2, Column3, Column4, Column5})
        DataGridView1.Location = New Point(13, 211)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(678, 309)
        DataGridView1.TabIndex = 9
        ' 
        ' hdr
        ' 
        hdr.HeaderText = "Layanan"
        hdr.MinimumWidth = 6
        hdr.Name = "hdr"
        hdr.Width = 125
        ' 
        ' Column2
        ' 
        Column2.HeaderText = "Jumlah"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.Width = 125
        ' 
        ' Column3
        ' 
        Column3.HeaderText = "Harga Satuan"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.Width = 125
        ' 
        ' Column4
        ' 
        Column4.HeaderText = "Diskon"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.Width = 125
        ' 
        ' Column5
        ' 
        Column5.HeaderText = "Subtotal"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.Width = 125
        ' 
        ' lblTotalBayar
        ' 
        lblTotalBayar.AutoSize = True
        lblTotalBayar.Location = New Point(437, 552)
        lblTotalBayar.Name = "lblTotalBayar"
        lblTotalBayar.Size = New Size(217, 20)
        lblTotalBayar.TabIndex = 10
        lblTotalBayar.Text = "Total Bayar                  Rp."
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(11F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(796, 608)
        Controls.Add(lblTotalBayar)
        Controls.Add(DataGridView1)
        Controls.Add(lblJumlah)
        Controls.Add(Label1)
        Controls.Add(TextBox1)
        Controls.Add(cboLayanan)
        Controls.Add(btnTransaksiBaru)
        Controls.Add(btnTambah)
        Controls.Add(lblLayanan)
        Controls.Add(lblJudul)
        Font = New Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4, 3, 4, 3)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(BindingSource1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblJudul As Label
    Friend WithEvents lblLayanan As Label
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnTransaksiBaru As Button
    Friend WithEvents cboLayanan As ComboBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lblJumlah As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents hdr As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
    Friend WithEvents lblTotalBayar As Label
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents BindingSource1 As BindingSource

End Class
