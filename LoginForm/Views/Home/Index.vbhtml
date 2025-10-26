@Code
    ViewData("Title") = "Home Page"
End Code

<main class="d-flex justify-content-center align-items-center" style="min-height:80vh; background-color:#f0f2f5;">
    <div class="card text-center shadow-lg p-5" style="max-width: 650px; width: 100%; border-radius:15px;">
        <div class="card-body">
            <h1 class="card-title mb-4" style="font-weight:1000; color:#0d6efd;">LOGIN FORM</h1>
            <p class="card-text mb-4" style="font-size:1.1rem; color:Black;">
                Welcome! Please login or register to continue.
            </p>

            <a href="@Url.Action("Login", "Account")" class="btn btn-success btn-lg mx-3 interactive-btn">Login</a>
            <a href="@Url.Action("Register", "Account")" class="btn btn-warning btn-lg mx-3 interactive-btn text-white">Register</a>
        </div>
    </div>
</main>


