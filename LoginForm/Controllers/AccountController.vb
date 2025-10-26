Imports System.Web.Mvc
Imports MySql.Data.MySqlClient
Imports LoginForm.Models

Public Class AccountController
    Inherits Controller

    '= CONNECTION =
    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("MySqlConnection").ConnectionString)
    End Function

    '= REGISTER (GET) =
    Function Register() As ActionResult
        Return View()
    End Function

    '= REGISTER (POST) =
    <HttpPost>
    Function Register(user As User) As ActionResult
        If Not ModelState.IsValid Then
            ViewBag.Error = "Please fill in all required fields."
            Return View()
        End If

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "
                    INSERT INTO users (name, username, password, email, address, sex, age)
                    VALUES (@name, @username, @password, @email, @address, @sex, @age)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@name", user.Name)
                    cmd.Parameters.AddWithValue("@username", user.Username)
                    cmd.Parameters.AddWithValue("@password", user.Password)
                    cmd.Parameters.AddWithValue("@email", user.Email)
                    cmd.Parameters.AddWithValue("@address", user.Address)
                    cmd.Parameters.AddWithValue("@sex", user.Sex)
                    cmd.Parameters.AddWithValue("@age", user.Age)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ViewBag.Message = "✅ Registration Successful!"
            Return View()
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                ViewBag.Error = "Username already exists."
            Else
                ViewBag.Error = "Database Error: " & ex.Message
            End If
            Return View()
        End Try
    End Function

    '= LOGIN (GET) =
    Function Login() As ActionResult
        Return View()
    End Function

    '= LOGIN (POST) =
    <HttpPost>
    Function Login(user As User) As ActionResult
        Using conn As MySqlConnection = GetConnection()
            conn.Open()
            Dim query As String = "SELECT * FROM users WHERE username=@username AND password=@password"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@username", user.Username)
                cmd.Parameters.AddWithValue("@password", user.Password)
                Dim reader = cmd.ExecuteReader()
                If reader.Read() Then
                    ' Store all user info in Session
                    Session("Id") = reader("id").ToString()
                    Session("Name") = reader("name").ToString()
                    Session("Username") = reader("username").ToString()
                    Session("Email") = reader("email").ToString()
                    Session("Address") = reader("address").ToString()
                    Session("Sex") = reader("sex").ToString()
                    Session("Age") = reader("age").ToString()
                    Return RedirectToAction("Dashboard")
                Else
                    ViewBag.Error = "Invalid username or password."
                    Return View()
                End If
            End Using
        End Using
    End Function

    '= DASHBOARD =
    Function Dashboard() As ActionResult
        If Session("Username") Is Nothing Then
            Return RedirectToAction("Login")
        End If

        ViewBag.Id = Session("Id")
        ViewBag.Name = Session("Name")
        ViewBag.Username = Session("Username")
        ViewBag.Email = Session("Email")
        ViewBag.Address = Session("Address")
        ViewBag.Sex = Session("Sex")
        ViewBag.Age = Session("Age")

        Return View()
    End Function

    '= DELETE =
    <HttpPost>
    Function DeleteUser(username As String) As ActionResult
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Dim query As String = "DELETE FROM users WHERE username=@username"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            Session.Clear()
            TempData("Message") = "🗑️ Your account has been deleted successfully."
            Return RedirectToAction("Login")
        Catch ex As Exception
            TempData("Message") = "❌ Error deleting account: " & ex.Message
            Return RedirectToAction("Dashboard")
        End Try
    End Function

    '= LOGOUT =
    Function Logout() As ActionResult
        Session.Clear()
        Return RedirectToAction("Login")
    End Function
End Class
