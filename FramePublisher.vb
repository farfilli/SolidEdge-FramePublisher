Imports SolidEdgeAssembly

Public Class fFramePublisher

    Dim objApp As SolidEdgeFramework.Application
    Dim objAsm As SolidEdgeAssembly.AssemblyDocument

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles BT_Create.Click

        ConnectToSolidEdge()

        SaveFileDialog1.Filter = "Assembly Documents (*.asm)|*.asm"
        If SaveFileDialog1.ShowDialog() = DialogResult.OK Then
            CreatePublishedFrame(SaveFileDialog1.FileName)
        Else
            Exit Sub
        End If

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

    Private Sub CreatePublishedFrame(FileName As String)

        Dim tmpPath As String = System.IO.Path.GetDirectoryName(FileName)
        Dim tmpNames As New List(Of String)

        For Each tmpOcc As Occurrence In objAsm.Occurrences
            If tmpOcc.IsStructuralFrameItem Then

                Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
                Dim StructuralFrameName As String = tmpFrame.Name
                Dim tmpName = tmpPath & "\" & tmpFrame.Name & " - " & IO.Path.GetFileNameWithoutExtension(tmpOcc.OccurrenceFileName) & " - " & tmpOcc.OccurrenceID.ToString & ".par"

                If Not IO.File.Exists(tmpName) Then

                    Try
                        StatusLabel.Text = "Saving " & IO.Path.GetFileName(tmpName) & "..."
                        objAsm.SaveModelAs(tmpOcc, tmpName)
                        tmpNames.Add(tmpName)
                    Catch ex As Exception
                        MessageBox.Show("An error occurred while saving " & tmpName & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                Else
                    MessageBox.Show("File " & tmpName & " already exists. Please move or rename the file and try again.", "File Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

            End If
        Next

        Dim tmpPublishedAsm As SolidEdgeAssembly.AssemblyDocument = objApp.Documents.Add("SolidEdge.AssemblyDocument")
        Dim tmpOccurrences As Occurrences = tmpPublishedAsm.Occurrences

        objApp.DoIdle()

        For Each item In tmpNames
            StatusLabel.Text = "Adding " & IO.Path.GetFileName(item) & " to assembly..."
            Dim tmpOccurrence As Occurrence = tmpOccurrences.AddByFilename(item)
        Next

        Dim tmpPropSet As SolidEdgeFramework.Properties = tmpPublishedAsm.Properties.Item("Custom")
        tmpPropSet.Add("FrameLink", objAsm.FullName)

        StatusLabel.Text = "Saving published frame assembly..."
        tmpPublishedAsm.SaveAs(FileName)

        StatusLabel.Text = "Published frame assembly created successfully."

    End Sub


    Private Sub UpdatePublishedFrame()


        Dim tmpPath As String = System.IO.Path.GetDirectoryName(objAsm.FullName)
        Dim tmpNames As List(Of String) = New List(Of String)

        Dim tmpPropSet As SolidEdgeFramework.Properties = objAsm.Properties.Item("Custom")
        Dim SourceAsm As String = ""

        Try
            SourceAsm = tmpPropSet.Item("FrameLink").Value
        Catch ex As Exception
            MessageBox.Show("The current assembly does not appear to be a published frame assembly. Please open a published frame assembly and try again.", "Invalid Assembly", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If Not IO.File.Exists(SourceAsm) Then
            MessageBox.Show("The source assembly file " & SourceAsm & " could not be found. Please ensure the file exists and try again.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim tmpPublishedAsm As SolidEdgeAssembly.AssemblyDocument = objAsm

        StatusLabel.Text = "Opening source assembly " & IO.Path.GetFileName(SourceAsm) & "..."
        objApp.Documents.Open(SourceAsm)
        objAsm = objApp.ActiveDocument

        For Each tmpOcc As Occurrence In objAsm.Occurrences
            If tmpOcc.IsStructuralFrameItem Then

                Dim tmpFrame As StructuralFrame = objAsm.StructuralFrames.GetStructuralFrameByOccurrence(tmpOcc)
                Dim StructuralFrameName As String = tmpFrame.Name
                Dim tmpName = tmpPath & "\" & tmpFrame.Name & " - " & IO.Path.GetFileNameWithoutExtension(tmpOcc.OccurrenceFileName) & " - " & tmpOcc.OccurrenceID.ToString & ".par"

                If Not IO.File.Exists(tmpName) Then

                    Try
                        StatusLabel.Text = "Saving " & IO.Path.GetFileName(tmpName) & "..."
                        objAsm.SaveModelAs(tmpOcc, tmpName)
                        tmpNames.Add(tmpName)
                    Catch ex As Exception
                        MessageBox.Show("An error occurred while saving " & tmpName & ": " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try

                End If

            End If
        Next

        objApp.Documents.Open(tmpPublishedAsm.FullName)
        Dim tmpOccurrences As Occurrences = tmpPublishedAsm.Occurrences

        objApp.DoIdle()

        For Each item In tmpNames
            StatusLabel.Text = "Adding " & IO.Path.GetFileName(item) & " to assembly..."
            tmpOccurrences.AddByFilename(item)
        Next

        StatusLabel.Text = "Published frame assembly updated successfully."

    End Sub


    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles BT_Update.Click

        ConnectToSolidEdge()

        UpdatePublishedFrame()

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



End Class
