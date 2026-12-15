Imports System.Drawing

Public Class Form1
    Private NodoRaiz As Nodo
    Private TotalNodos As Integer = 0
    Private Const LIMITE_NODOS As Integer = 31
    Private ReadOnly radioNodo As Integer = 20
    Private ReadOnly fuenteNodo As New Font("Segoe UI", 9, FontStyle.Bold)
    Private ReadOnly brochaTexto As Brush = Brushes.White
    Private ReadOnly brochaNodo As Brush = Brushes.OrangeRed
    Private ReadOnly lapizNodo As New Pen(Color.Black, 2)
    Private colaNodos As Queue(Of Nodo)
    Private listaResultados As New List(Of String)
    Private listaHojas As New List(Of Integer)

    Private Function InsertarPorNivel(raiz As Nodo, valor As Integer) As Nodo
        Dim nuevo As New Nodo(valor)

        If raiz Is Nothing Then
            TotalNodos = 1
            Return nuevo
        End If

        If TotalNodos >= LIMITE_NODOS Then
            MessageBox.Show("Se alcanzó el límite de 31 nodos.", "Límite alcanzado")
            Return raiz
        End If

        Dim cola As New Queue(Of Nodo)
        cola.Enqueue(raiz)

        While cola.Count > 0
            Dim actual = cola.Dequeue()

            If actual.Izquierdo Is Nothing Then
                actual.Izquierdo = nuevo
                TotalNodos += 1
                Exit While
            Else
                cola.Enqueue(actual.Izquierdo)
            End If

            If actual.Derecho Is Nothing Then
                actual.Derecho = nuevo
                TotalNodos += 1
                Exit While
            Else
                cola.Enqueue(actual.Derecho)
            End If
        End While

        Return raiz
    End Function

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        If NodoRaiz Is Nothing Then Exit Sub
        DibujarNodo(e.Graphics, NodoRaiz, Panel1.Width \ 2, 50, Panel1.Width \ 4)
    End Sub

    Private Sub DibujarNodo(g As Graphics, nodo As Nodo, x As Integer, y As Integer, offset As Integer)
        If nodo Is Nothing Then Return


        If nodo.Izquierdo IsNot Nothing Then
            g.DrawLine(lapizNodo, x, y, x - offset, y + 60)
            DibujarNodo(g, nodo.Izquierdo, x - offset, y + 60, offset \ 2)
        End If
        If nodo.Derecho IsNot Nothing Then
            g.DrawLine(lapizNodo, x, y, x + offset, y + 60)
            DibujarNodo(g, nodo.Derecho, x + offset, y + 60, offset \ 2)
        End If

        g.FillEllipse(brochaNodo, x - radioNodo, y - radioNodo, radioNodo * 2, radioNodo * 2)
        g.DrawEllipse(lapizNodo, x - radioNodo, y - radioNodo, radioNodo * 2, radioNodo * 2)
        Dim strSize As SizeF = g.MeasureString(nodo.Valor.ToString(), fuenteNodo)
        g.DrawString(nodo.Valor.ToString(), fuenteNodo, brochaTexto, x - strSize.Width / 2, y - strSize.Height / 2)
    End Sub

    Private Sub agregarb_Click(sender As Object, e As EventArgs) Handles agregarb.Click
        Dim valorStr As String = InputBox("Ingrese un número:", "Agregar Nodo")
        If valorStr = "" Then Exit Sub

        Dim valor As Integer
        If Not Integer.TryParse(valorStr, valor) Then
            MessageBox.Show("Ingrese un número válido.")
            Exit Sub
        End If

        NodoRaiz = InsertarPorNivel(NodoRaiz, valor)
        Panel1.Invalidate()
    End Sub

    Private Sub analizarb_Click(sender As Object, e As EventArgs) Handles analizarb.Click
        If NodoRaiz Is Nothing Then
            MessageBox.Show("El árbol está vacío.")
            Exit Sub
        End If

        RaizTxt.Text = NodoRaiz.Valor.ToString()
        PadresTxt.Text = ObtenerPadres(NodoRaiz)
        HijosTxt.Text = ObtenerHijos(NodoRaiz)
        HermanosTxt.Text = ObtenerHermanos(NodoRaiz)
        HojasTxt.Text = String.Join(", ", ObtenerHojas(NodoRaiz))
        InnordenTxt.Text = String.Join(", ", Inorden(NodoRaiz))
        PreordenTxt.Text = String.Join(", ", Preorden(NodoRaiz))
        PostordenTxt.Text = String.Join(", ", Postorden(NodoRaiz))
        AlturaTxt.Text = Altura(NodoRaiz).ToString()
        AnchuraTxt.Text = Anchura(NodoRaiz).ToString()
        PesoTxt.Text = ContarNodos(NodoRaiz).ToString()
    End Sub
    Private Function ContarNodos(nodo As Nodo) As Integer
        If nodo Is Nothing Then Return 0
        Return 1 + ContarNodos(nodo.Izquierdo) + ContarNodos(nodo.Derecho)
    End Function

    Private Function Altura(nodo As Nodo) As Integer
        If nodo Is Nothing Then Return 0
        Return 1 + Math.Max(Altura(nodo.Izquierdo), Altura(nodo.Derecho))
    End Function

    Private Function Anchura(raiz As Nodo) As Integer
        If raiz Is Nothing Then Return 0
        Dim cola As New Queue(Of Nodo)
        cola.Enqueue(raiz)
        Dim maxWidth As Integer = 0

        While cola.Count > 0
            Dim nivelCount = cola.Count
            maxWidth = Math.Max(maxWidth, nivelCount)
            For i = 1 To nivelCount
                Dim actual = cola.Dequeue()
                If actual.Izquierdo IsNot Nothing Then cola.Enqueue(actual.Izquierdo)
                If actual.Derecho IsNot Nothing Then cola.Enqueue(actual.Derecho)
            Next
        End While

        Return maxWidth
    End Function
    Private Function ObtenerPadres(raiz As Nodo) As String
        Dim resultado As New List(Of String)
        Dim cola As New Queue(Of Nodo)
        cola.Enqueue(raiz)

        While cola.Count > 0
            Dim actual = cola.Dequeue()
            Dim hijos As New List(Of Integer)

            If actual.Izquierdo IsNot Nothing Then hijos.Add(actual.Izquierdo.Valor)
            If actual.Derecho IsNot Nothing Then hijos.Add(actual.Derecho.Valor)

            If hijos.Count > 0 Then
                resultado.Add($"{actual.Valor}({String.Join(",", hijos)})")
            End If

            If actual.Izquierdo IsNot Nothing Then cola.Enqueue(actual.Izquierdo)
            If actual.Derecho IsNot Nothing Then cola.Enqueue(actual.Derecho)
        End While

        Return String.Join(", ", resultado)
    End Function

    Private Function ObtenerHijos(raiz As Nodo) As String
        Dim lista As New List(Of String)
        Dim cola As New Queue(Of Nodo)
        cola.Enqueue(raiz)

        While cola.Count > 0
            Dim actual = cola.Dequeue()
            Dim hijos As New List(Of Integer)

            If actual.Izquierdo IsNot Nothing Then hijos.Add(actual.Izquierdo.Valor)
            If actual.Derecho IsNot Nothing Then hijos.Add(actual.Derecho.Valor)

            If hijos.Count > 0 Then
                lista.Add($"({String.Join(",", hijos)}){actual.Valor}")
            End If

            If actual.Izquierdo IsNot Nothing Then cola.Enqueue(actual.Izquierdo)
            If actual.Derecho IsNot Nothing Then cola.Enqueue(actual.Derecho)
        End While

        Return String.Join(", ", lista)
    End Function

    Private Function ObtenerHermanos(raiz As Nodo) As String
        Dim lista As New List(Of String)
        Dim cola As New Queue(Of Nodo)
        cola.Enqueue(raiz)

        While cola.Count > 0
            Dim actual = cola.Dequeue()
            If actual.Izquierdo IsNot Nothing AndAlso actual.Derecho IsNot Nothing Then
                lista.Add($"({actual.Izquierdo.Valor},{actual.Derecho.Valor})")
            End If
            If actual.Izquierdo IsNot Nothing Then cola.Enqueue(actual.Izquierdo)
            If actual.Derecho IsNot Nothing Then cola.Enqueue(actual.Derecho)
        End While

        Return String.Join(", ", lista)
    End Function

    Private Function ObtenerHojas(nodo As Nodo) As List(Of Integer)
        Dim hojas As New List(Of Integer)
        If nodo Is Nothing Then Return hojas

        If nodo.Izquierdo Is Nothing AndAlso nodo.Derecho Is Nothing Then
            hojas.Add(nodo.Valor)
        Else
            hojas.AddRange(ObtenerHojas(nodo.Izquierdo))
            hojas.AddRange(ObtenerHojas(nodo.Derecho))
        End If
        Return hojas
    End Function

    Private Function Inorden(nodo As Nodo) As List(Of Integer)
        Dim lista As New List(Of Integer)
        If nodo Is Nothing Then Return lista
        lista.AddRange(Inorden(nodo.Izquierdo))
        lista.Add(nodo.Valor)
        lista.AddRange(Inorden(nodo.Derecho))
        Return lista
    End Function

    Private Function Preorden(nodo As Nodo) As List(Of Integer)
        Dim lista As New List(Of Integer)
        If nodo Is Nothing Then Return lista
        lista.Add(nodo.Valor)
        lista.AddRange(Preorden(nodo.Izquierdo))
        lista.AddRange(Preorden(nodo.Derecho))
        Return lista
    End Function

    Private Function Postorden(nodo As Nodo) As List(Of Integer)
        Dim lista As New List(Of Integer)
        If nodo Is Nothing Then Return lista
        lista.AddRange(Postorden(nodo.Izquierdo))
        lista.AddRange(Postorden(nodo.Derecho))
        lista.Add(nodo.Valor)
        Return lista
    End Function


    Private Sub limpiarb_Click(sender As Object, e As EventArgs) Handles limpiarb.Click
        NodoRaiz = Nothing
        TotalNodos = 0
        Panel1.Invalidate()

        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Clear()
            End If
        Next

        MessageBox.Show("El árbol se ha limpiado.")
    End Sub
End Class
Public Class Nodo
    Public Valor As Integer
    Public Izquierdo As Nodo
    Public Derecho As Nodo

    Public Sub New(v As Integer)
        Valor = v
    End Sub
End Class

