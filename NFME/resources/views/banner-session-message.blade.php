@if (session('academic-year-status'))
    <p class="text-success">
        <i class="bi bi-exclamation-diamond-fill me-2"></i> {{ session('academic-year-status') }}
    </p>
@endif