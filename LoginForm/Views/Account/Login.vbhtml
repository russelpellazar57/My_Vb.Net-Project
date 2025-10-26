@ModelType LoginForm.Models.User

@Code
    ViewData("Title") = "Login"
End Code

<main class="d-flex justify-content-center align-items-center" style="min-height:80vh; background-color:#f0f2f5;">
    <div class="card shadow-lg p-5" style="max-width: 500px; width: 100%; border-radius:15px;">
        <div class="card-body">
            <h2 class="text-center mb-4"  style="font-weight:1000; color:#0d6efd;">LOGIN</h2>

            @If ViewBag.Error IsNot Nothing Then
                @<div class="alert alert-danger">@ViewBag.Error</div>
            End If

            @Using Html.BeginForm()
                @<text>
                    <div class="mb-3">
                        @Html.LabelFor(Function(m) m.Username, New With {.class = "form-label"})
                        @Html.TextBoxFor(Function(m) m.Username, New With {.class = "form-control", .placeholder = "Enter username"})
                    </div>

                    <div class="mb-4">
                        @Html.LabelFor(Function(m) m.Password, New With {.class = "form-label"})
                        <div class="input-group">
                            @Html.PasswordFor(Function(m) m.Password, New With {.class = "form-control", .id = "Password", .placeholder = "Enter password"})
                            <button type="button" class="btn btn-outline-secondary" id="togglePasswordBtn" onclick="togglePassword()" style="border-top-left-radius:0; border-bottom-left-radius:0;">
                                <span id="pw-icon">
                                    <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="currentColor" viewBox="0 0 16 16">
                                        <path d="M16 8s-3-5.333-8-5.333S0 8 0 8s3 5.333 8 5.333S16 8 16 8z" />
                                        <path d="M8 10.667A2.667 2.667 0 1 0 8 5.333a2.667 2.667 0 0 0 0 5.334z" fill="#fff" />
                                    </svg>
                                </span>
                            </button>
                        </div>
                    </div>

                    <button type="submit" class="btn btn-success btn-lg w-100 mb-3">Login</button>
                </text>
            End Using

            <div class="text-center">
                <a href="@Url.Action("Register")" class="text-decoration-none">Don't have an account? Register</a>
            </div>
        </div>
    </div>
</main>

<script>

    function togglePassword() {
        var pw = document.getElementById('Password');
        var icon = document.getElementById('pw-icon');
        if (!pw) return;

        if (pw.type === 'password') {
            pw.type = 'text';
            icon.innerHTML = eyeSlashSvg;
        } else {
            pw.type = 'password';
            icon.innerHTML = eyeSvg;
        }
    }
</script>
