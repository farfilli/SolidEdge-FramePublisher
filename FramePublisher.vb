Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports OpenMcdf
Imports OpenMcdf.Ole
Imports SolidEdgeAssembly
Imports SolidEdgeFrameworkSupport
Imports SolidEdgePart

Public Class fFramePublisher

    Dim objApp As SolidEdgeFramework.Application
    Dim objAsm As SolidEdgeAssembly.AssemblyDocument

    Dim ListOfStructuralFrame As List(Of _StructuralFrame)
    Dim PublishedFrame As _PublishedFrame

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles BT_Create.Click

        ConnectToSolidEdge()

        SaveFileDialog1.Filter = "Assembly Documents (*.asm)|*.asm"

        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            ListOfStructuralFrame = PopulateListOfFrames()
            PublishedFrame = New _PublishedFrame(SaveFileDialog1.FileName, objAsm, ListOfStructuralFrame)
            'PublishedFrame = New _PublishedFrame("C:\Users\stazione41\Documents\Frame Publisher\Test1.asm", objAsm, ListOfStructuralFrame)
        Else
            Exit Sub
        End If

        'SaveFileDialog1.Filter = "Assembly Documents (*.asm)|*.asm"
        'If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
        '    CreatePublishedFrame(SaveFileDialog1.FileName)
        'Else
        '    Exit Sub
        'End If

        DisconnectFromSolidEdge()

    End Sub

    Private Sub ConnectToSolidEdge()

        objApp = GetObject(, "SolidEdge.Application")
        objAsm = objApp.ActiveDocument

    End Sub

    Private Sub DisconnectFromSolidEdge()
        objApp = Nothing
        objAsm = Nothing
    End Sub

    ''###### OLD VERSION
    'Private Sub CreatePublishedFrame(FileName As String)

    '    Dim tmpPath As String = System.IO.Path.GetDirectoryName(FileName)
    '    Dim tmpNames As New List(Of String)

    '    ListOfStructuralFrame = New List(Of _StructuralFrame)

    '    For Each tmpOcc As Occurrence In objAsm.Occurrences
    '        If tmpOcc.IsStructuralFrameItem Then

    '            Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
    '            Dim StructuralFrameName As String = tmpFrame.Name


    '            If Not ListOfStructuralFrame.Contains(ListOfStructuralFrame.Where(Function(x) x.Name = StructuralFrameName).FirstOrDefault) Then
    '                Dim NewStructuralFrame As _StructuralFrame = New _StructuralFrame With {.Name = StructuralFrameName, .Occurrences = New List(Of Occurrence)}
    '                ListOfStructuralFrame.Add(NewStructuralFrame)
    '            End If


    '            Dim tmpName = tmpPath & "\" & IO.Path.GetFileNameWithoutExtension(tmpOcc.OccurrenceFileName) & " - " & tmpOcc.OccurrenceID.ToString & ".par"

    '            If Not IO.File.Exists(tmpName) Then

    '                Try
    '                    StatusLabel.Text = "Saving " & IO.Path.GetFileName(tmpName) & "..."
    '                    objAsm.SaveModelAs(tmpOcc, tmpName)



    '                    Using cf = RootStorage.Open(tmpName, IO.FileMode.Open, IO.FileAccess.ReadWrite, StorageModeFlags.None)
    '                        Dim cs = cf.OpenStream("DocumentSummaryInformation")
    '                        Dim co = New OpenMcdf.Ole.OlePropertiesContainer(cs)

    '                        If Not IsNothing(co.UserDefinedProperties) Then

    '                            Dim OLEProp As OpenMcdf.Ole.OleProperty = Nothing
    '                            Dim UserProperties As OpenMcdf.Ole.OlePropertiesContainer = co.UserDefinedProperties
    '                            Dim NewPropertyId As UInteger

    '                            If UserProperties.PropertyNames.Keys.Count = 0 Then
    '                                ' The first two PropertyIDs (0 and 1) are reserved.  (Saw a reference to this somewhere in the OpenMCDF source code.)
    '                                NewPropertyId = 2
    '                            Else
    '                                ' Could possibly find an unused ID number.  Going with .Max() + 1 for now.
    '                                NewPropertyId = CType(UserProperties.PropertyNames.Keys.Max() + 1, UInteger)
    '                            End If

    '                            OLEProp = UserProperties.AddUserDefinedProperty(OpenMcdf.Ole.VTPropertyType.VT_LPWSTR, "FrameGroup")
    '                            OLEProp.Value = tmpFrame.Name
    '                            OLEProp = UserProperties.AddUserDefinedProperty(OpenMcdf.Ole.VTPropertyType.VT_LPWSTR, "FrameLink")
    '                            OLEProp.Value = objAsm.FullName

    '                            co.Save(cs)

    '                        End If
    '                    End Using




    '                    tmpNames.Add(tmpName)
    '                Catch ex As Exception
    '                    MessageBox.Show("An error occurred while saving " & tmpName & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '                End Try

    '            Else
    '                MessageBox.Show("File " & tmpName & " already exists. Please move or rename the file and try again.", "File Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            End If

    '        End If
    '    Next

    '    Dim tmpPublishedAsm As SolidEdgeAssembly.AssemblyDocument = objApp.Documents.Add("SolidEdge.AssemblyDocument")
    '    Dim tmpOccurrences As Occurrences = tmpPublishedAsm.Occurrences

    '    objApp.DoIdle()

    '    For Each item In tmpNames
    '        StatusLabel.Text = "Adding " & IO.Path.GetFileName(item) & " to assembly..."
    '        Dim tmpOccurrence As Occurrence = tmpOccurrences.AddByFilename(item)


    '        Dim _PropSet As SolidEdgeFramework.Properties = tmpOccurrence.PartDocument.Properties.Item("Custom")
    '        Dim tmpName = _PropSet.Item("FrameGroup").Value
    '        Dim _tmp = ListOfStructuralFrame.FirstOrDefault(Function(x) x.Name = tmpName)
    '        _tmp.Occurrences.Add(tmpOccurrence)

    '    Next

    '    For Each frame In ListOfStructuralFrame
    '        Dim tmpGroup = tmpPublishedAsm.AssemblyGroups.Add(frame.Occurrences.Count, frame.Occurrences.ToArray())
    '        tmpGroup.Name = frame.Name
    '    Next


    '    Dim tmpPropSet As SolidEdgeFramework.Properties = tmpPublishedAsm.Properties.Item("Custom")
    '    tmpPropSet.Add("FrameLink", objAsm.FullName)

    '    StatusLabel.Text = "Saving published frame assembly..."
    '    tmpPublishedAsm.SaveAs(FileName)

    '    StatusLabel.Text = "Published frame assembly created successfully."

    'End Sub

    'Private Sub UpdatePublishedFrame()


    '    Dim tmpPath As String = System.IO.Path.GetDirectoryName(objAsm.FullName)
    '    Dim tmpNames As List(Of String) = New List(Of String)

    '    Dim tmpPropSet As SolidEdgeFramework.Properties = objAsm.Properties.Item("Custom")
    '    Dim SourceAsm As String = ""

    '    Try
    '        SourceAsm = tmpPropSet.Item("FrameLink").Value
    '    Catch ex As Exception
    '        MessageBox.Show("The current assembly does not appear to be a published frame assembly. Please open a published frame assembly and try again.", "Invalid Assembly", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Exit Sub
    '    End Try

    '    If Not IO.File.Exists(SourceAsm) Then
    '        MessageBox.Show("The source assembly file " & SourceAsm & " could not be found. Please ensure the file exists and try again.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        Exit Sub
    '    End If

    '    Dim tmpPublishedAsm As SolidEdgeAssembly.AssemblyDocument = objAsm

    '    StatusLabel.Text = "Opening source assembly " & IO.Path.GetFileName(SourceAsm) & "..."
    '    objApp.Documents.Open(SourceAsm)
    '    objAsm = objApp.ActiveDocument

    '    For Each tmpOcc As Occurrence In objAsm.Occurrences
    '        If tmpOcc.IsStructuralFrameItem Then

    '            Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
    '            Dim StructuralFrameName As String = tmpFrame.Name
    '            Dim tmpName = tmpPath & "\" & tmpFrame.Name & " - " & IO.Path.GetFileNameWithoutExtension(tmpOcc.OccurrenceFileName) & " - " & tmpOcc.OccurrenceID.ToString & ".par"

    '            If Not IO.File.Exists(tmpName) Then

    '                Try
    '                    StatusLabel.Text = "Saving " & IO.Path.GetFileName(tmpName) & "..."
    '                    objAsm.SaveModelAs(tmpOcc, tmpName)
    '                    tmpNames.Add(tmpName)
    '                Catch ex As Exception
    '                    MessageBox.Show("An error occurred while saving " & tmpName & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '                End Try

    '            End If

    '        End If
    '    Next

    '    objApp.Documents.Open(tmpPublishedAsm.FullName)
    '    Dim tmpOccurrences As Occurrences = tmpPublishedAsm.Occurrences

    '    objApp.DoIdle()

    '    For Each item In tmpNames
    '        StatusLabel.Text = "Adding " & IO.Path.GetFileName(item) & " to assembly..."
    '        tmpOccurrences.AddByFilename(item)
    '    Next

    '    StatusLabel.Text = "Published frame assembly updated successfully."

    'End Sub


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles BT_Update.Click

        ConnectToSolidEdge()

        Dim tmpPropSet2 As SolidEdgeFramework.Properties = objAsm.Properties.Item("Custom")
        Dim tmpPublishedAsmFullName As String = ""

        Try
            tmpPublishedAsmFullName = tmpPropSet2.Item("PublishedLink").Value
        Catch ex As Exception

        End Try

        If tmpPublishedAsmFullName <> "" Then
            If IO.File.Exists(tmpPublishedAsmFullName) Then
                ListOfStructuralFrame = PopulateListOfFrames()
                PublishedFrame = New _PublishedFrame(tmpPublishedAsmFullName, objAsm, ListOfStructuralFrame)
            Else
                MessageBox.Show("The published frame assembly file " & tmpPublishedAsmFullName & " could not be found. Please ensure the file exists and try again.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
        Else
            MessageBox.Show("The current assembly does not appear to be linked to a published frame assembly. Please open a published frame assembly and try again.", "Invalid Assembly", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        DisconnectFromSolidEdge()

    End Sub

    Private Sub BT_Analyze_Click(sender As Object, e As EventArgs) Handles BT_Analyze.Click
        If Me.Height = 390 Then
            Me.Height = 90
        Else
            AnalyzeFrames()
            Me.Height = 390
        End If
    End Sub

    Private Sub fFramePublisher_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Height = 90
        TV_Frames.ExpandAll()
    End Sub


    Private Sub AnalyzeFrames()

        TV_Frames.Nodes.Clear()

        ConnectToSolidEdge()

        Dim rootNode = TV_Frames.Nodes.Add("Structural Frames")

        For Each tmpFrame As StructuralFrame In objAsm.StructuralFrames
            Dim StructuralFrameName As String = tmpFrame.Name
            If Not rootNode.Nodes.ContainsKey(StructuralFrameName) Then rootNode.Nodes.Add(StructuralFrameName, StructuralFrameName)
        Next

        For Each tmpOcc As Occurrence In objAsm.Occurrences

            If tmpOcc.IsStructuralFrameItem Then

                Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
                Dim StructuralFrameName As String = tmpFrame.Name
                rootNode.Nodes.Item(StructuralFrameName).Nodes.Add(tmpOcc.Name & " - " & tmpOcc.OccurrenceID.ToString)

            End If
        Next

        TV_Frames.ExpandAll()

        DisconnectFromSolidEdge()

    End Sub

    Private Sub TreeView1_MouseDown(sender As Object, e As MouseEventArgs) Handles TV_Frames.MouseDown
        Dim info As TreeViewHitTestInfo = TV_Frames.HitTest(e.X, e.Y)

        If info.Node Is Nothing Then Exit Sub

        If info.Location = TreeViewHitTestLocations.Image Then
            Dim nodo As TreeNode = info.Node

            If nodo.ImageKey = "Checked" Then
                nodo.ImageKey = "Unchecked"
                nodo.SelectedImageKey = "Unchecked"
            ElseIf nodo.ImageKey = "Unchecked" Or nodo.ImageIndex = -1 Then
                nodo.ImageKey = "Checked"
                nodo.SelectedImageKey = "Checked"
            End If

        End If
    End Sub






    Private Function PopulateListOfFrames() As List(Of _StructuralFrame)

        Dim _ListOfStructuralFrame = New List(Of _StructuralFrame)

        For Each tmpOcc As Occurrence In objAsm.Occurrences
            If tmpOcc.IsStructuralFrameItem Then

                Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
                Dim StructuralFrameName As String = tmpFrame.Name

                If Not _ListOfStructuralFrame.Contains(_ListOfStructuralFrame.FirstOrDefault(Function(x) x.Name = StructuralFrameName)) Then
                    Dim NewStructuralFrame As _StructuralFrame = New _StructuralFrame With {.Name = StructuralFrameName, .Occurrences = New List(Of Occurrence)}
                    NewStructuralFrame.Occurrences.Add(tmpOcc)

                    _ListOfStructuralFrame.Add(NewStructuralFrame)
                Else

                    _ListOfStructuralFrame.FirstOrDefault(Function(x) x.Name = StructuralFrameName).Occurrences.Add(tmpOcc)

                End If
            End If
        Next

        If _ListOfStructuralFrame.Count = 0 Then
            MessageBox.Show("No structural frames were found in the active assembly.", "No Structural Frames", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return Nothing
        Else
            Return _ListOfStructuralFrame
        End If

    End Function

End Class

Public Class _StructuralFrame
    Public Name As String
    Public Occurrences As List(Of Occurrence)
End Class

Public Class _PublishedFrame

    Public FullName As String   'Full path to the published frame assembly (e.g. "C:\Frames\PublishedFrame.asm")
    Public FileName As String   'File name of the published frame assembly (e.g. "PublishedFrame.asm")
    Public Path As String       'Path to the published frame assembly (e.g. "C:\Frames")
    Public SourceAssembly As SolidEdgeAssembly.AssemblyDocument     'Reference to the source assembly document that the frames are being published from
    Public ListOfFrames As List(Of _StructuralFrame)
    Public ListOfFiles As List(Of _PublishedFile)

    Public Sub New(PublishedAssembly As String, SourceAssembly As SolidEdgeAssembly.AssemblyDocument, ListOfFrames As List(Of _StructuralFrame))

        Me.FullName = PublishedAssembly
        Me.FileName = IO.Path.GetFileNameWithoutExtension(Me.FullName)
        Me.Path = IO.Path.GetDirectoryName(Me.FullName)
        Me.SourceAssembly = SourceAssembly
        Me.ListOfFrames = ListOfFrames
        UpdateListOfFiles()
        UpdateFiles(SourceAssembly.Application)

    End Sub

    Public Function PublishedFileName(occurrence As Occurrence) As String
        Return Path & "\" & IO.Path.GetFileNameWithoutExtension(occurrence.OccurrenceFileName) & " - " & occurrence.OccurrenceID.ToString & ".par"
    End Function


    Public Sub UpdateListOfFiles()

        ListOfFiles = New List(Of _PublishedFile)

        If Not IsNothing(ListOfFrames) Then
            For Each frame In ListOfFrames
                For Each occ In frame.Occurrences
                    ListOfFiles.Add(New _PublishedFile(SourceAssembly.FullName, frame.Name, PublishedFileName(occ), occ))
                Next
            Next
        End If

    End Sub

    Public Sub UpdateFiles(SolidEdgeApp As SolidEdgeFramework.Application)

        For Each item In ListOfFiles

            If Not item.Exists Then

                Try

                    SourceAssembly.SaveModelAs(item.Occurrence, item.FileName)

                    Using cf = RootStorage.Open(item.FileName, IO.FileMode.Open, IO.FileAccess.ReadWrite, StorageModeFlags.None)
                        Dim cs = cf.OpenStream("DocumentSummaryInformation")
                        Dim co = New OpenMcdf.Ole.OlePropertiesContainer(cs)

                        If Not IsNothing(co.UserDefinedProperties) Then

                            Dim OLEProp As OpenMcdf.Ole.OleProperty = Nothing
                            Dim UserProperties As OpenMcdf.Ole.OlePropertiesContainer = co.UserDefinedProperties
                            Dim NewPropertyId As UInteger

                            If UserProperties.PropertyNames.Keys.Count = 0 Then
                                ' The first two PropertyIDs (0 and 1) are reserved.  (Saw a reference to this somewhere in the OpenMCDF source code.)
                                NewPropertyId = 2
                            Else
                                ' Could possibly find an unused ID number.  Going with .Max() + 1 for now.
                                NewPropertyId = CType(UserProperties.PropertyNames.Keys.Max() + 1, UInteger)
                            End If

                            OLEProp = UserProperties.AddUserDefinedProperty(OpenMcdf.Ole.VTPropertyType.VT_LPWSTR, "FrameGroup")
                            OLEProp.Value = item.FrameGroup
                            OLEProp = UserProperties.AddUserDefinedProperty(OpenMcdf.Ole.VTPropertyType.VT_LPWSTR, "FrameLink")
                            OLEProp.Value = item.FrameLink

                            co.Save(cs)

                        End If
                    End Using

                Catch ex As Exception
                    MessageBox.Show("An error occurred while saving " & item.FileName & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            End If

        Next

        Dim tmpPublishedAsm As SolidEdgeAssembly.AssemblyDocument

        If Not IO.File.Exists(FullName) Then
            tmpPublishedAsm = SolidEdgeApp.Documents.Add("SolidEdge.AssemblyDocument")
            tmpPublishedAsm.SaveAs(FullName)
            Dim tmpPropSet As SolidEdgeFramework.Properties = tmpPublishedAsm.Properties.Item("Custom")
            tmpPropSet.Add("FrameLink", SourceAssembly.FullName)

            Dim tmpPropSet2 As SolidEdgeFramework.Properties = SourceAssembly.Properties.Item("Custom")
            tmpPropSet2.Add("PublishedLink", tmpPublishedAsm.FullName)

        Else
            tmpPublishedAsm = SolidEdgeApp.Documents.Open(FullName)
        End If

        Dim tmpOccurrences As Occurrences = tmpPublishedAsm.Occurrences

        SolidEdgeApp.DoIdle()


        For Each item In ListOfFiles

            Dim tmpOccurrence As Occurrence = FindOccurrence(item.FileName, tmpOccurrences)

            If tmpOccurrence Is Nothing Then
                tmpOccurrence = tmpOccurrences.AddByFilename(item.FileName)
                item.PublishedOccurrence = tmpOccurrence
            Else
                item.PublishedOccurrence = tmpOccurrence
            End If

        Next


        Dim gruppi = ListOfFiles.
        GroupBy(Function(f) f.FrameGroup).
        Select(Function(g) New With {
            .FrameGroup = g.Key,
            .Occurrences = g.Select(Function(f) f.PublishedOccurrence).ToArray()
        }).
        ToList()


        For Each gruppo In gruppi

            Dim _Group As AssemblyGroup = Nothing

            If tmpPublishedAsm.AssemblyGroups.Count > 0 Then
                For Each TmpGroup In tmpPublishedAsm.AssemblyGroups
                    If TmpGroup.Name = gruppo.FrameGroup Then
                        _Group = TmpGroup
                        Exit For
                    End If
                Next
            End If

            If IsNothing(_Group) Then
                _Group = tmpPublishedAsm.AssemblyGroups.Add(gruppo.Occurrences.Count, gruppo.Occurrences.ToArray())
                _Group.Name = gruppo.FrameGroup
            Else
                _Group.AddToGroup(gruppo.Occurrences.Count, gruppo.Occurrences.ToArray())
                RemoveOutdatedOccurrences(_Group, gruppo.Occurrences.ToList)
            End If

        Next

        tmpPublishedAsm.Save()

    End Sub

    Public Function FindOccurrence(FullName As String, Occurrences As Occurrences) As Occurrence
        For Each occurrence As Occurrence In Occurrences
            If occurrence.OccurrenceDocument.FullName = FullName Then
                Return occurrence
            End If
        Next
        Return Nothing
    End Function

    Public Sub RemoveOutdatedOccurrences(Group As AssemblyGroup, Occurrences As List(Of Occurrence))

        Dim GroupOccurrences(Group.NumComponents) As Object
        Group.GetComponents(GroupOccurrences)

        Dim OccurrenceToRemove As New List(Of Occurrence)

        For Each item As Object In GroupOccurrences
            Dim tmpOccurrence As Occurrence = CType(item, Occurrence)
            If Not Occurrences.Contains(tmpOccurrence) Then
                If Not IsNothing(tmpOccurrence) Then OccurrenceToRemove.Add(tmpOccurrence)
            End If
        Next

        For i = OccurrenceToRemove.Count - 1 To 0 Step -1
            OccurrenceToRemove(i).Delete()
        Next


    End Sub

End Class

Public Class _PublishedFile

    Public FrameLink As String      'Full path to the source assembly that the frame belongs to
    Public FrameGroup As String     'Name of the frame group that the file belongs to (e.g. "Frame1", "Frame2", etc.)
    Public FileName As String       'Full path to the published frame file (e.g. "C:\Frames\Frame1 - OccurrenceID.par")
    Public Exists As Boolean
    Public Occurrence As Occurrence
    Public PublishedOccurrence As Occurrence

    Public Sub New(FrameLink As String, FrameGroup As String, FileName As String, Occurrence As Occurrence)
        Me.FrameLink = FrameLink
        Me.FrameGroup = FrameGroup
        Me.FileName = FileName
        Me.Occurrence = Occurrence
        Exists = IO.File.Exists(FileName)
    End Sub

End Class