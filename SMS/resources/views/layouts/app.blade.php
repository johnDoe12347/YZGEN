<!doctype html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- CSRF Token -->
    <meta name="csrf-token" content="{{ csrf_token() }}">
    <title>School Management System-SMS</title>
    <link rel="shortcut icon" href="{{asset('favicon_io/favicon.ico')}}">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&display=swap" rel="stylesheet">
    <link rel="dns-prefetch" href="//fonts.gstatic.com">
    <link href="https://fonts.googleapis.com/css?family=Nunito" rel="stylesheet">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp

@if ($isEnableServer)
    <!-- server version js and css     -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="/public/js/bootstrap.bundle.min.js"></script>
    <script src="/public/js/masonry.pkgd.min.js"></script>
    <link href="/public/css/bootstrap.min.css" rel="stylesheet">
    <link href="/public/css/app.css" rel="stylesheet">
@else
    <!-- jQuery local version -->
    <script src="{{ asset('js/jquery-3.6.0.min.js') }}"></script>
    <script src="/js/bootstrap.bundle.min.js"></script>
    <script src="/js/masonry.pkgd.min.js"></script>
    <link href="/css/bootstrap.min.css" rel="stylesheet">
    <link href="/css/app.css" rel="stylesheet">
@endif
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-datepicker@1.10.0/dist/css/bootstrap-datepicker.min.css">
    <!-- Bootstrap Datepicker JS (REQUIRED) -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap-datepicker@1.10.0/dist/js/bootstrap-datepicker.min.js"></script>
</head>

<body style="font-family: 'Inter', sans-serif;">
    <!-- ================= FULL PAGE LOADER ================= -->
<div id="pageLoader"
    style="
        position: fixed;
        top: 0; left: 0;
        width: 100%; height: 100%;
        background: white;
        display: flex;
        flex-direction: column;
        justify-content: center;
        align-items: center;
        z-index: 9999;
        transition: opacity 0.4s;
    ">
    <div style="width: 300px; height: 8px; background: #ddd; border-radius: 10px;">
        <div id="loaderProgress"
            style="
                width: 0%;
                height: 100%;
                background: #0d6efd;
                border-radius: 10px;
                transition: width 0.2s;
            ">
        </div>
    </div>
    <p class="mt-3 fw-bold">Loading...</p>
</div>
    <div id="app">
        @php
            $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
            $isEnableServer = env('IS_ENABLE_SERVER', false);
                if ($isEnableServer) {
                    $logoPath = $imagePathPrefix . '/yzgenLogo.svg';
                } else {
                    $logoPath = '/yzgenLogo.svg';
                }
        @endphp
        <nav class="navbar  sticky-top navbar-expand-lg navbar-light bg-white border-btm-e6 ">
            <div class="d-flex justify-content-between flex-grow-1">
                <a class="navbar-brand " href="{{ route('admin-dashboard') }}">
                    <img src="{{ asset($logoPath) }}" alt="preview school logo">
                </a>
                <button class="navbar-toggler" type="button" data-bs-toggle="offcanvas" data-bs-target="#leftMenu"
                    aria-controls="leftMenu" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="navbarSupportedContent">
                    <!-- Left Side Of Navbar -->
                    @auth
                        @php
                            $latest_school_session = \App\Models\SchoolSession::latest()->first();
                            $current_school_session_name = null;
                            if ($latest_school_session) {
                                $current_school_session_name = $latest_school_session->session_name;
                            }
                             $school_sessions = \App\Models\SchoolSession::all(); // fetch all sessions for dropdown
                        @endphp
                        <ul class="navbar-nav d-sm-none d-lg-block">
                            <li class="nav-item">
                            <form action="{{ route('session.browse') }}" method="POST" id="navbarSetSessionForm" class="d-flex justify-content-between align-items-center">
                            @csrf
                                @php
                                    $currentBrowseId = session('browse_session_id', $latest_school_session->id ?? null);
                                    $currentBrowseName = session('browse_session_name', $latest_school_session->session_name ?? '');
                                    $isPrevious = $currentBrowseId != ($latest_school_session->id ?? null);
                                @endphp
                               <div class="d-flex align-items-center gap-2">
                                @if($isPrevious)
                                    <p class="mb-0 text-nowrap">@lang('localizationkeys.PreviousAcademicSessions')</p>
                                @else
                                    <p class="mb-0 text-nowrap">@lang('localizationkeys.CurrentAcademicSession')</p>
                                @endif

                                <select class="form-select form-select-sm w-auto" name="session_id" onchange="this.form.submit()" required>
                                    @foreach($school_sessions as $school_session)
                                        <option value="{{ $school_session->id }}"
                                            {{ $currentBrowseId == $school_session->id ? 'selected' : '' }}>
                                            {{ $school_session->session_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>
                            </form>
                        </li>
                        </ul>
                    @endauth
                    <!-- Right Side Of Navbar -->
                    <ul class="navbar-nav ms-auto">
                        <!-- Authentication Links -->
                        @guest
                            @if (Route::has('login'))
                                <li class="nav-item">
                                    <a class="nav-link" href="">{{ __('Login') }}</a>
                                </li>
                            @endif
                        @else
                            <li class="nav-item dropdown">
                                <a id="navbarDropdown" class="nav-link dropdown-toggle" href="#" role="button"
                                    data-bs-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                    <span class="badge bg-light text-dark">{{ ucfirst(Auth::user()->role) }}</span>
                                    {{ Auth::user()->last_name }}
                                </a>
                                <div class="dropdown-menu dropdown-menu-end" aria-labelledby="navbarDropdown">
                                    <a class="dropdown-item" href="{{ route('password.edit') }}">
                                        <i class="bi bi-key me-2"></i> @lang('localizationkeys.ChangePassword')
                                    </a>
                                    <a class="dropdown-item" href="{{ route('logout') }}"
                                        onclick="return confirm('Are you sure to logout?')">
                                        <i class="bi bi-door-open me-2"></i>@lang('localizationkeys.Logout')
                                    </a>
                                </div>
                            </li>
                            <li class="nav-item dropdown">
                            <a id="navbarDropdown" class="nav-link dropdown-toggle" href="#" role="button"
                                data-bs-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                                @switch(app()->getLocale())
                                    @case('en')
                                        English
                                        @break
                                    @case('mm')
                                        မြန်မာ
                                        @break
                                    @default
                                        Language
                                @endswitch
                            </a>
                            <div class="dropdown-menu dropdown-menu-end" aria-labelledby="navbarDropdown">
                                <a class="dropdown-item @if(app()->getLocale() === 'en') active @endif" 
                                href="{{ route('locale.set', 'en') }}">
                                    English
                                </a>
                                <a class="dropdown-item @if(app()->getLocale() === 'mm') active @endif" 
                                href="{{ route('locale.set', 'mm') }}">
                                    မြန်မာ
                                </a>
                            </div>
                        </li>
                        @endguest
                    </ul>
                </div>
            </div>
        </nav>
        <main>
            @yield('content')
        </main>
    </div>
</body>

</html>
<script>
// ================= REAL PAGE LOAD PROGRESS BAR =================
const progressBar = document.getElementById("loaderProgress");
const loader = document.getElementById("pageLoader");

// Count loadable elements (images, scripts, CSS)
const resources = document.querySelectorAll("img, script, link[rel='stylesheet']");
let loaded = 0;
let total = resources.length;

// Update bar based on loaded resources
function updateProgress() {
    loaded++;
    let percent = Math.floor((loaded / total) * 100);
    progressBar.style.width = percent + "%";
}

// Attach listeners
resources.forEach(res => {
    if (res.complete) {
        updateProgress();
    } else {
        res.addEventListener("load", updateProgress);
        res.addEventListener("error", updateProgress);
    }
});

// When fully loaded
window.onload = function () {
    progressBar.style.width = "100%";

    setTimeout(() => {
        loader.style.opacity = "0";
        setTimeout(() => loader.remove(), 400);
    }, 150);
};
</script>
