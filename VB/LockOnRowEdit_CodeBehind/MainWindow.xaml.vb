Imports DevExpress.Mvvm
Imports DevExpress.Xpf.Grid
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Threading

Namespace LockOnRowEdit_CodeBehind

    Public Class DataItem
        Inherits BindableBase

        Public Property Id As Integer
            Get
                Return GetValue(Of Integer)()
            End Get

            Set(ByVal value As Integer)
                SetValue(value)
            End Set
        End Property

        Public Property Name As String
            Get
                Return GetValue(Of String)()
            End Get

            Set(ByVal value As String)
                SetValue(value)
            End Set
        End Property

        Public Property Value As Integer
            Get
                Return GetValue(Of Integer)()
            End Get

            Set(ByVal value As Integer)
                SetValue(value)
            End Set
        End Property

        Public Property ShouldUpdate As Boolean
            Get
                Return GetValue(Of Boolean)()
            End Get

            Set(ByVal value As Boolean)
                SetValue(value)
            End Set
        End Property

        Public Sub New(ByVal random As Random, ByVal id As Integer)
            Me.Id = id
            Name = $"Item {id}"
            Value = random.Next(1, 100)
            ShouldUpdate = True
        End Sub
    End Class

    Public Partial Class MainWindow
        Inherits Window

        Private data As List(Of DataItem)

        Private updateTimer As DispatcherTimer

        Private updatesLocker As Boolean

        Private random As Random

        Public Sub New()
            Me.InitializeComponent()
            random = New Random()
            data = New List(Of DataItem)(Enumerable.Range(0, 20).[Select](Function(i) New DataItem(random, i)))
            Me.grid.ItemsSource = data
            updateTimer = New DispatcherTimer() With {.Interval = TimeSpan.FromMilliseconds(1)}
            AddHandler updateTimer.Tick, AddressOf UpdateRows
            updateTimer.Start()
        End Sub

        Private Sub OnRowEditStarted(ByVal sender As Object, ByVal e As RowEditStartedEventArgs)
            CSharpImpl.__Assign(updatesLocker, True)
        End Sub

        Private Sub OnRowEditFinished(ByVal sender As Object, ByVal e As RowEditFinishedEventArgs)
            CSharpImpl.__Assign(updatesLocker, False)
        End Sub

        Private Sub UpdateRows(ByVal sender As Object, ByVal e As EventArgs)
            If Not updatesLocker Then
                Dim row = data(random.Next(0, data.Count))
                If row.ShouldUpdate Then
                    row.Value = random.Next(1, 100)
                End If
            End If
        End Sub

        Private Class CSharpImpl

            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
