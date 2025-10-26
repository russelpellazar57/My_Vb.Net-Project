@Code
    ViewData("Title") = "Dashboard"
End Code

<main class="container mt-5">
    <div class="card shadow p-4" style="border-radius:15px;">
        <h2 class="text-primary text-center mb-4">
            Welcome, @ViewBag.Name! 👋
        </h2>

        @If TempData("Message") IsNot Nothing Then
            @<div class="alert alert-info text-center">@TempData("Message")</div>
        End If

        <table class="table table-bordered table-striped text-center align-middle">
            <thead class="table-primary">
                <tr>
                    <th>Name</th>
                    <th>Username</th>
                    <th>Email</th>
                    <th>Address</th>
                    <th>Sex</th>
                    <th>Age</th>
                    <th style="width:180px;">Action</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>@ViewBag.Name</td>
                    <td>@ViewBag.Username</td>
                    <td>@ViewBag.Email</td>
                    <td>@ViewBag.Address</td>
                    <td>@ViewBag.Sex</td>
                    <td>@ViewBag.Age</td>
                    <td>
                        

                        @Using Html.BeginForm("DeleteUser", "Account", FormMethod.Post, New With {.style = "display:inline;"})
                            @<text>
                                <input type="hidden" name="username" value="@ViewBag.Username" />
                                <button type="submit" class="btn btn-danger btn-sm"
                                        onclick="return confirm('Are you sure you want to delete your account?');">
                                    🗑️ Delete
                                </button>
                            </text>
                        End Using
                    </td>
                </tr>
            </tbody>
        </table>

        <div class="text-center mt-4">
            <a href="@Url.Action("Logout", "Account")" class="btn btn-secondary px-4">Logout</a>
        </div>
    </div>
</main>
