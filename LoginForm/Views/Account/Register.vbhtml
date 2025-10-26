@ModelType LoginForm.Models.User

@Code
    ViewData("Title") = "Register"
End Code

<main class="d-flex justify-content-center align-items-center" style="min-height:80vh; background-color:#f0f2f5;">
    <div class="card shadow-lg p-5" style="max-width: 500px; width: 100%; border-radius:15px;">
        <div class="card-body">
            <h2 class="text-center mb-4" style="font-weight:1000; color:#0d6efd;">REGISTRATION FORM</h2>

            @If ViewBag.Message IsNot Nothing Then
                @<div class="alert alert-success">@ViewBag.Message</div>
            End If

            @If ViewBag.Error IsNot Nothing Then
                @<div class="alert alert-danger">@ViewBag.Error</div>
            End If

            @Using Html.BeginForm()
                @<text>
                    <!-- NAME -->
                    <div class="mb-3">
                        @Html.Label("Full Name", New With {.class = "form-label"})
                        @Html.TextBox("Name", Nothing, New With {.class = "form-control", .placeholder = "Enter full name"})
                    </div>

                    <!-- USERNAME -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Username, New With {.class = "form-label"})
                        @Html.TextBoxFor(Function(m) m.Username, New With {.class = "form-control", .placeholder = "Enter username"})
                    </div>

                    <!-- PASSWORD -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Password, New With {.class = "form-label"})
                        <div class="input-group">
                            @Html.PasswordFor(Function(m) m.Password, New With {.class = "form-control", .id = "Password", .placeholder = "Enter password"})
                            <button type="button" class="btn btn-outline-secondary" id="togglePasswordBtn" onclick="togglePassword()" style="border-top-left-radius:0; border-bottom-left-radius:0;">
                                <span id="pw-icon">👁️</span>
                            </button>
                        </div>
                    </div>

                    <!-- EMAIL -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Email, New With {.class = "form-label"})
                        @Html.TextBoxFor(Function(m) m.Email, New With {.class = "form-control", .type = "email", .placeholder = "Enter email"})
                    </div>

                    <!-- ADDRESS -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Address, New With {.class = "form-label"})
                        @Html.TextBoxFor(Function(m) m.Address, New With {.class = "form-control", .placeholder = "Enter address"})
                    </div>

                    <!-- SEX -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Sex, New With {.class = "form-label"})
                        @Html.DropDownListFor(Function(m) m.Sex,
                            New SelectList(New List(Of String) From {"Male", "Female"}),
                            "Select sex", New With {.class = "form-select"})
                    </div>

                    <!-- AGE -->
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Age, New With {.class = "form-label"})
                        @Html.TextBoxFor(Function(m) m.Age, New With {.class = "form-control", .type = "number", .placeholder = "Enter age"})
                    </div>

                    <button type="submit" class="btn btn-primary btn-lg w-100 mb-3">Register</button>
                </text>
            End Using

            <div class="text-center">
                <a href="@Url.Action("Login")" class="text-decoration-none">Already have an account? Login</a>
            </div>
        </div>
    </div>
</main>

<script>
    function togglePassword() {
        var pw = document.getElementById('Password');
        if (pw.type === 'password') {
            pw.type = 'text';
        } else {
            pw.type = 'password';
        }
    }
</script>
