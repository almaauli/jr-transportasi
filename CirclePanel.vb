Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class CirclePanel
    Inherits Panel

    Private _warnaIsi As Color = Color.White

    <Browsable(False)>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property WarnaIsi As Color
        Get
            Return _warnaIsi
        End Get
        Set(value As Color)
            _warnaIsi = value
            Me.Invalidate()
        End Set
    End Property

    Public Sub New()
        Me.Size = New Size(50, 50)
        Me.BackColor = Color.Transparent
        Me.DoubleBuffered = True
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(2, 2, Me.Width - 5, Me.Height - 5)

        Using brush As New SolidBrush(_warnaIsi)
            e.Graphics.FillEllipse(brush, rect)
        End Using

        Using pen As New Pen(Color.FromArgb(244, 196, 48), 2)
            e.Graphics.DrawEllipse(pen, rect)
        End Using

    End Sub
End Class
