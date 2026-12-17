
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedPanel
    Inherits Panel

    Public Sub New()
        Me.DoubleBuffered = True
        Me.BackColor = Color.White
        Me.BorderStyle = BorderStyle.None
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        Dim radius As Integer = 15
        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)

        Using path As New GraphicsPath()
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90)
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90)
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90)
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90)
            path.CloseFigure()

            Me.Region = New Region(path)
        End Using
    End Sub
End Class
