Imports System.ComponentModel.DataAnnotations

Namespace Models
    Public Class User
        <Key>
        Public Property Id As Integer

        <Required(ErrorMessage:="Full Name is required")>
        Public Property Name As String

        <Required(ErrorMessage:="Username is required")>
        Public Property Username As String

        <Required(ErrorMessage:="Password is required")>
        Public Property Password As String

        <Required(ErrorMessage:="Email is required")>
        <EmailAddress(ErrorMessage:="Please enter a valid email address")>
        Public Property Email As String

        <Required(ErrorMessage:="Address is required")>
        Public Property Address As String

        <Required(ErrorMessage:="Sex is required")>
        Public Property Sex As String

        <Required(ErrorMessage:="Age is required")>
        <Range(1, 120, ErrorMessage:="Please enter a valid age")>
        Public Property Age As Integer
    End Class
End Namespace
