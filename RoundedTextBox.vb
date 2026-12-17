
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Runtime.InteropServices

Public Class RoundedTextBox
    Inherits UserControl

    Private WithEvents txt As New TextBox()

    Private placeholderText As String = ""

    Private Const EM_SETCUEBANNER As Integer = &H1501

    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(
        hWnd As IntPtr,
        msg As Integer,
        wParam As IntPtr,
        lParam As String
    ) As IntPtr
    End Function

    Public Sub New()
        Me.Size = New Size(250, 40)
        Me.BackColor = Color.White
        Me.Padding = New Padding(10, 8, 10, 5)

        txt.BorderStyle = BorderStyle.None
        txt.Font = New Font("Segoe UI", 10)
        txt.Dock = DockStyle.Fill

        Me.Controls.Add(txt)
    End Sub

    <System.ComponentModel.Browsable(True)>
    <System.ComponentModel.DesignerSerializationVisibility(
        System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property Placeholder As String
        Get
            Return placeholderText
        End Get
        Set(value As String)
            placeholderText = value
            TerapkanPlaceholder()
        End Set
    End Property
    Public Overrides Property Text As String
        Get
            Return txt.Text
        End Get
        Set(value As String)
            txt.Text = value
        End Set
    End Property
    Private Sub txt_TextChanged(sender As Object, e As EventArgs) Handles txt.TextChanged
        OnTextChanged(e)
    End Sub
    Private Sub TerapkanPlaceholder()
        If txt.IsHandleCreated Then
            SendMessage(
                txt.Handle,
                EM_SETCUEBANNER,
                IntPtr.Zero,
                placeholderText
            )
        End If
    End Sub

    Private Sub txt_HandleCreated(
        sender As Object,
        e As EventArgs
    ) Handles txt.HandleCreated
        TerapkanPlaceholder()
    End Sub

    <System.ComponentModel.Browsable(True)>
    <System.ComponentModel.DesignerSerializationVisibility(
        System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property UseSystemPasswordChar As Boolean
        Get
            Return txt.UseSystemPasswordChar
        End Get
        Set(value As Boolean)
            txt.UseSystemPasswordChar = value
        End Set
    End Property

    <System.ComponentModel.Browsable(True)>
    <System.ComponentModel.DesignerSerializationVisibility(
        System.ComponentModel.DesignerSerializationVisibility.Visible)>
    Public Property PasswordChar As Char
        Get
            Return txt.PasswordChar
        End Get
        Set(value As Char)
            txt.PasswordChar = value
        End Set
    End Property
    Public Sub Clear()
        txt.Clear()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim r As Integer = 5
        Dim rect As New Rectangle(
            1, 1, Me.Width - 3, Me.Height - 3
        )

        Using path As New GraphicsPath()
            path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90)
            path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90)
            path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90)
            path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90)
            path.CloseFigure()

            Me.Region = New Region(path)

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Using pen As New Pen(Color.FromArgb(139, 139, 139), 2)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub

End Class
