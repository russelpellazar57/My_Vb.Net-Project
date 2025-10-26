@Code
    ViewData("Title") = "Contact"
End Code

<main class="d-flex justify-content-center align-items-center" style="min-height:80vh;">
    <div class="card shadow-lg p-5 text-center" style="max-width: 600px; width: 100%;">
        <h2 class="card-title mb-3">@ViewData("Title")</h2>
        <h4 class="card-subtitle mb-4 text-muted">@ViewData("Message")</h4>

        <p class="card-text mb-3">
            You can reach us using the contact details below. We're always happy to help!
        </p>

        <address class="mb-3">
           
            Russel O. Pellazar<br />
            <abbr title="Phone"></abbr> 096651883423
        </address>

        <a href="@Url.Action("Index", "Home")" class="btn btn-primary btn-lg interactive-btn">Back to Home</a>
    </div>
</main>

