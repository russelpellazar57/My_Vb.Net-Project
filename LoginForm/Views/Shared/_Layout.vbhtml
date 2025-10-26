<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>@ViewBag.Title - My ASP.NET Application</title>
    @Styles.Render("~/Content/css")
    @Scripts.Render("~/bundles/modernizr")
</head>
<body>
    <nav class="navbar navbar-expand-sm navbar-toggleable-sm navbar-dark bg-dark shadow-sm">
        <div class="container">
            @Html.ActionLink("LoginForm", "Index", "Home", New With {.area = ""}, New With {.class = "navbar-brand interactive-btn"})

            <button type="button" class="navbar-toggler" data-bs-toggle="collapse" data-bs-target=".navbar-collapse" title="Toggle navigation" aria-controls="navbarSupportedContent"
                    aria-expanded="false" aria-label="Toggle navigation">
                <span class="navbar-toggler-icon"></span>
            </button>

            <div class="collapse navbar-collapse d-sm-inline-flex justify-content-between">
                <ul class="navbar-nav flex-grow-1">

                    @Code
                        If Session("Username") IsNot Nothing Then
                    End Code
                    <li class="nav-item mx-2">
                        @Html.ActionLink("Dashboard", "Dashboard", "Account", Nothing, New With {.class = "nav-link interactive-btn"})
                    </li>
                    <li class="nav-item mx-2">
                        @Html.ActionLink("About", "About", "Home", Nothing, New With {.class = "nav-link interactive-btn"})
                    </li>
                    <li class="nav-item mx-2">
                        @Html.ActionLink("Contact", "Contact", "Home", Nothing, New With {.class = "nav-link interactive-btn"})
                    </li>

                    @Code
                    End If
                    End Code

                </ul>
            </div>
        </div>
    </nav>

    <div class="container body-content mt-4">
        @RenderBody()
        <hr />
        <footer class="text-center py-3">
            <p>&copy; @DateTime.Now.Year - My ASP.NET Application</p>
        </footer>
    </div>

    @Scripts.Render("~/bundles/jquery")
    @Scripts.Render("~/bundles/bootstrap")
    @RenderSection("scripts", required:=False)
</body>
</html>
