<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fFramePublisher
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fFramePublisher))
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:1")
        Dim TreeNode2 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:2")
        Dim TreeNode3 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:3")
        Dim TreeNode4 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:4")
        Dim TreeNode5 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:5")
        Dim TreeNode6 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Struttura_1", New System.Windows.Forms.TreeNode() {TreeNode1, TreeNode2, TreeNode3, TreeNode4, TreeNode5})
        Dim TreeNode7 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:6")
        Dim TreeNode8 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:7")
        Dim TreeNode9 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:8")
        Dim TreeNode10 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Struttura_2", New System.Windows.Forms.TreeNode() {TreeNode7, TreeNode8, TreeNode9})
        Dim TreeNode11 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:9")
        Dim TreeNode12 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("40x40 - Angolare.par:10")
        Dim TreeNode13 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Struttura_3", New System.Windows.Forms.TreeNode() {TreeNode11, TreeNode12})
        Dim TreeNode14 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Componenti struttura", New System.Windows.Forms.TreeNode() {TreeNode6, TreeNode10, TreeNode13})
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.BT_Create = New System.Windows.Forms.ToolStripButton()
        Me.BT_Update = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.BT_Analyze = New System.Windows.Forms.ToolStripButton()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TV_Frames = New System.Windows.Forms.TreeView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.Gainsboro
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BT_Create, Me.BT_Update, Me.ToolStripSeparator1, Me.BT_Analyze})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStrip1.Size = New System.Drawing.Size(284, 31)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'BT_Create
        '
        Me.BT_Create.Image = CType(resources.GetObject("BT_Create.Image"), System.Drawing.Image)
        Me.BT_Create.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BT_Create.Margin = New System.Windows.Forms.Padding(2, 1, 0, 2)
        Me.BT_Create.Name = "BT_Create"
        Me.BT_Create.Size = New System.Drawing.Size(69, 28)
        Me.BT_Create.Text = "Create"
        '
        'BT_Update
        '
        Me.BT_Update.Image = CType(resources.GetObject("BT_Update.Image"), System.Drawing.Image)
        Me.BT_Update.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BT_Update.Name = "BT_Update"
        Me.BT_Update.Size = New System.Drawing.Size(73, 28)
        Me.BT_Update.Text = "Update"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 31)
        '
        'BT_Analyze
        '
        Me.BT_Analyze.Image = CType(resources.GetObject("BT_Analyze.Image"), System.Drawing.Image)
        Me.BT_Analyze.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BT_Analyze.Name = "BT_Analyze"
        Me.BT_Analyze.Size = New System.Drawing.Size(76, 28)
        Me.BT_Analyze.Text = "Analyze"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.BackColor = System.Drawing.Color.White
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 329)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(284, 22)
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.TabIndex = 1
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(39, 17)
        Me.StatusLabel.Text = "Ready"
        '
        'TV_Frames
        '
        Me.TV_Frames.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TV_Frames.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TV_Frames.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TV_Frames.FullRowSelect = True
        Me.TV_Frames.ImageKey = "unchecked"
        Me.TV_Frames.ImageList = Me.ImageList1
        Me.TV_Frames.Location = New System.Drawing.Point(0, 31)
        Me.TV_Frames.Name = "TV_Frames"
        TreeNode1.Name = "Node2"
        TreeNode1.Text = "40x40 - Angolare.par:1"
        TreeNode2.Name = "Node3"
        TreeNode2.Text = "40x40 - Angolare.par:2"
        TreeNode3.Name = "Node4"
        TreeNode3.Text = "40x40 - Angolare.par:3"
        TreeNode4.Name = "Node5"
        TreeNode4.Text = "40x40 - Angolare.par:4"
        TreeNode5.Name = "Node6"
        TreeNode5.Text = "40x40 - Angolare.par:5"
        TreeNode6.ImageKey = "gift"
        TreeNode6.Name = "Node1"
        TreeNode6.SelectedImageKey = "gift"
        TreeNode6.Text = "Struttura_1"
        TreeNode7.Name = "Node9"
        TreeNode7.Text = "40x40 - Angolare.par:6"
        TreeNode8.Name = "Node10"
        TreeNode8.Text = "40x40 - Angolare.par:7"
        TreeNode9.Name = "Node13"
        TreeNode9.Text = "40x40 - Angolare.par:8"
        TreeNode10.ImageKey = "gift"
        TreeNode10.Name = "Node7"
        TreeNode10.SelectedImageKey = "gift"
        TreeNode10.Text = "Struttura_2"
        TreeNode11.Name = "Node11"
        TreeNode11.Text = "40x40 - Angolare.par:9"
        TreeNode12.Name = "Node12"
        TreeNode12.Text = "40x40 - Angolare.par:10"
        TreeNode13.ImageKey = "gift"
        TreeNode13.Name = "Node8"
        TreeNode13.SelectedImageKey = "gift"
        TreeNode13.Text = "Struttura_3"
        TreeNode14.ImageKey = "product"
        TreeNode14.Name = "Node0"
        TreeNode14.SelectedImageKey = "product"
        TreeNode14.Text = "Componenti struttura"
        Me.TV_Frames.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode14})
        Me.TV_Frames.SelectedImageKey = "unchecked"
        Me.TV_Frames.Size = New System.Drawing.Size(284, 298)
        Me.TV_Frames.TabIndex = 2
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "unchecked")
        Me.ImageList1.Images.SetKeyName(1, "checked")
        '
        'fFramePublisher
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 351)
        Me.Controls.Add(Me.TV_Frames)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "fFramePublisher"
        Me.Text = "Frame publisher for Solid Edge v.0.1"
        Me.TopMost = True
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents BT_Create As ToolStripButton
    Friend WithEvents BT_Update As ToolStripButton
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents StatusLabel As ToolStripStatusLabel
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents BT_Analyze As ToolStripButton
    Friend WithEvents TV_Frames As TreeView
    Friend WithEvents ImageList1 As ImageList
End Class
