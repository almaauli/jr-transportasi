Imports System.ComponentModel
Imports System.Drawing.Drawing2D

Public Class FotoBulat
    Inherits PictureBox

    Private _warnaBingkai As Color = Color.FromArgb(245, 197, 48)
    Private _tebalBingkai As Integer = 0

    <Category("Appearance")>
    <DefaultValue(GetType(Color), "245, 197, 48")>
    Public Property WarnaBingkai As Color
        Get
            Return _warnaBingkai
        End Get
        Set(value As Color)
            _warnaBingkai = value
            Invalidate()
        End Set
    End Property

    <Category("Appearance")>
    <DefaultValue(0)>
    Public Property TebalBingkai As Integer
        Get
            Return _tebalBingkai
        End Get
        Set(value As Integer)
            _tebalBingkai = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    Public Sub New()
        Me.DoubleBuffered = True
        Me.SizeMode = PictureBoxSizeMode.Zoom
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(pe As PaintEventArgs)
        Dim g = pe.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        ' latar belakang kontrol (supaya sudut luar lingkaran menyatu dengan induk)
        If Parent IsNot Nothing Then
            Using b As New SolidBrush(Parent.BackColor)
                g.FillRectangle(b, ClientRectangle)
            End Using
        End If

        Dim t = _tebalBingkai
        Dim rect As New Rectangle(t \ 2, t \ 2, Width - t - 1, Height - t - 1)

        Using gp As New GraphicsPath()
            gp.AddEllipse(rect)
            g.SetClip(gp)

            If Image IsNot Nothing Then
                ' potong tengah foto jadi persegi supaya tidak gepeng
                Dim sisi = Math.Min(Image.Width, Image.Height)
                Dim src As New Rectangle((Image.Width - sisi) \ 2,
                                         (Image.Height - sisi) \ 2,
                                         sisi, sisi)
                g.DrawImage(Image, rect, src, GraphicsUnit.Pixel)
            Else
                g.FillEllipse(Brushes.Gainsboro, rect)
            End If

            g.ResetClip()
        End Using

        If t > 0 Then
            Using pen As New Pen(_warnaBingkai, t)
                g.DrawEllipse(pen, rect)
            End Using
        End If
    End Sub
End Class