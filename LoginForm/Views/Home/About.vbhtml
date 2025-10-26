@Code
    ViewData("Title") = "About Us"
End Code

<main class="d-flex justify-content-center align-items-center" style="min-height:80vh;">
    <div class="card shadow-lg p-5 text-center" style="max-width: 600px; width: 100%;">
        <h2 class="card-title mb-3">@ViewData("Title")</h2>
        <h4 class="card-subtitle mb-4 text-muted">Learn more about our project and goals</h4>

        <p class="card-text mb-3">
            Welcome to our ASP.NET project! This platform allows you to register, log in,
            and explore all the features seamlessly.
        </p>

        <p class="card-text mb-4">
            Our goal is to build a clean and responsive website while learning practical web development skills.
        </p>

      
        <a href="@Url.Action("Index", "Home")" class="btn btn-primary btn-lg interactive-btn">
            Back to Home
        </a>
    </div>
</main>
