<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAssignment
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dtpAssignedDate = New System.Windows.Forms.DateTimePicker()
        Me.txtTicketID = New System.Windows.Forms.TextBox()
        Me.txtAsignmentID = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnLoadAssignment = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.dgvTicketAssignment = New System.Windows.Forms.DataGridView()
        Me.txtAssignedTo = New System.Windows.Forms.TextBox()
        Me.BtnNew = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvTicketAssignment, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(271, 37)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(183, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Ticket Assignment Manager"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtAssignedTo)
        Me.GroupBox1.Controls.Add(Me.dtpAssignedDate)
        Me.GroupBox1.Controls.Add(Me.txtTicketID)
        Me.GroupBox1.Controls.Add(Me.txtAsignmentID)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 95)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.GroupBox1.Size = New System.Drawing.Size(1000, 212)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Ticket Assignment"
        '
        'dtpAssignedDate
        '
        Me.dtpAssignedDate.Location = New System.Drawing.Point(239, 158)
        Me.dtpAssignedDate.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dtpAssignedDate.Name = "dtpAssignedDate"
        Me.dtpAssignedDate.Size = New System.Drawing.Size(265, 22)
        Me.dtpAssignedDate.TabIndex = 10
        '
        'txtTicketID
        '
        Me.txtTicketID.Location = New System.Drawing.Point(239, 77)
        Me.txtTicketID.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtTicketID.Name = "txtTicketID"
        Me.txtTicketID.ReadOnly = True
        Me.txtTicketID.Size = New System.Drawing.Size(132, 22)
        Me.txtTicketID.TabIndex = 9
        '
        'txtAsignmentID
        '
        Me.txtAsignmentID.Location = New System.Drawing.Point(239, 43)
        Me.txtAsignmentID.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtAsignmentID.Name = "txtAsignmentID"
        Me.txtAsignmentID.ReadOnly = True
        Me.txtAsignmentID.Size = New System.Drawing.Size(132, 22)
        Me.txtAsignmentID.TabIndex = 8
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(28, 46)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(98, 17)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Assignment ID"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(28, 158)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(100, 17)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Assigned Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(28, 111)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 17)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Assigned To"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(28, 75)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 17)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Ticket ID"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(865, 461)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(136, 28)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnLoadAssignment
        '
        Me.btnLoadAssignment.Location = New System.Drawing.Point(865, 410)
        Me.btnLoadAssignment.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnLoadAssignment.Name = "btnLoadAssignment"
        Me.btnLoadAssignment.Size = New System.Drawing.Size(136, 28)
        Me.btnLoadAssignment.TabIndex = 3
        Me.btnLoadAssignment.Text = "Load Assignment"
        Me.btnLoadAssignment.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(865, 329)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(136, 28)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'dgvTicketAssignment
        '
        Me.dgvTicketAssignment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTicketAssignment.Location = New System.Drawing.Point(16, 314)
        Me.dgvTicketAssignment.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvTicketAssignment.Name = "dgvTicketAssignment"
        Me.dgvTicketAssignment.RowHeadersWidth = 51
        Me.dgvTicketAssignment.Size = New System.Drawing.Size(827, 212)
        Me.dgvTicketAssignment.TabIndex = 6
        '
        'txtAssignedTo
        '
        Me.txtAssignedTo.Location = New System.Drawing.Point(239, 111)
        Me.txtAssignedTo.Name = "txtAssignedTo"
        Me.txtAssignedTo.Size = New System.Drawing.Size(140, 22)
        Me.txtAssignedTo.TabIndex = 11
        '
        'BtnNew
        '
        Me.BtnNew.Location = New System.Drawing.Point(865, 529)
        Me.BtnNew.Margin = New System.Windows.Forms.Padding(4)
        Me.BtnNew.Name = "BtnNew"
        Me.BtnNew.Size = New System.Drawing.Size(136, 28)
        Me.BtnNew.TabIndex = 7
        Me.BtnNew.Text = "New"
        Me.BtnNew.UseVisualStyleBackColor = True
        '
        'frmAssignment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1060, 623)
        Me.Controls.Add(Me.BtnNew)
        Me.Controls.Add(Me.dgvTicketAssignment)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnLoadAssignment)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "frmAssignment"
        Me.Text = "frmAssignment"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvTicketAssignment, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dtpAssignedDate As DateTimePicker
    Friend WithEvents txtTicketID As TextBox
    Friend WithEvents txtAsignmentID As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnLoadAssignment As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents dgvTicketAssignment As DataGridView
    Friend WithEvents txtAssignedTo As TextBox
    Friend WithEvents BtnNew As Button
End Class
