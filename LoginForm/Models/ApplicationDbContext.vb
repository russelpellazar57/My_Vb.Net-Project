Imports System.Data.Entity
Imports MySql.Data.EntityFramework
Imports LoginForm.Models

Public Class ApplicationDbContext
    Inherits DbContext

    Public Sub New()

        MyBase.New("name=MySqlConnection")
    End Sub

    ' Table mapping
    Public Property Users As DbSet(Of User)
End Class
