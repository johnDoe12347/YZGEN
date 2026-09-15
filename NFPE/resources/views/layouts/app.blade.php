<!doctype html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- CSRF Token -->
    <meta name="csrf-token" content="{{ csrf_token() }}">
    <title>NFPEMS</title>
    <link rel="shortcut icon" href="{{asset('favicon_io/favicon.ico')}}">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0/css/all.min.css">
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Inter:ital,opsz,wght@0,14..32,100..900;1,14..32,100..900&display=swap"rel="stylesheet">
    <link rel="dns-prefetch" href="//fonts.gstatic.com">
    <link href="https://fonts.googleapis.com/css?family=Nunito" rel="stylesheet">
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Myanmar&display=swap" rel="stylesheet">
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp
@if ($isEnableServer)
    <!-- server version js and css    -->
     <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="/public/js/bootstrap.bundle.min.js"></script>
    <script src="/public/js/masonry.pkgd.min.js"></script>
    <link href="/public/css/bootstrap.min.css" rel="stylesheet">
    <link href="/public/css/app.css" rel="stylesheet">
@else
 <!-- local version js and css    -->
    <script src="{{ asset('js/jquery-3.6.0.min.js') }}"></script>
    <script src="/js/bootstrap.bundle.min.js"></script>
    <script src="/js/masonry.pkgd.min.js"></script>
    <link href="/css/bootstrap.min.css" rel="stylesheet">
    <link href="/css/app.css" rel="stylesheet">
@endif
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
    <script>
      window.appLocale = "{{ app()->getLocale() }}";
    </script>
</head>
<body style="font-family: 'Inter', sans-serif;">
    <div id="app">
        <nav class="navbar  sticky-top navbar-expand-lg navbar-light bg-white border-btm-e6 ">
            <div class="d-flex justify-content-between align-items-center flex-grow-1 w-100">
                @if (auth()->check() && auth()->user()->role === 'Admin' || auth()->user()->role === 'Staff' || auth()->user()->role === 'HeadOffice' )
                <a class="navbar-brand col-lg-2  ms-3" href="{{ route('dashboard') }}" style="padding:0px;margin:0px">
                    @if ($isEnableServer)                 
                    <img src="{{ asset('public/NFPEMS.png') }}" alt="NFPE logo" style="width: 150px;">
                    @else
                    <img src="{{ asset('NFPEMS.png') }}" alt="NFPE logo" style="width: 150px;">
                    @endif
                </a>
                @elseif (auth()->check() && auth()->user()->role === 'TownshipUserRole')
                <a class="navbar-brand col-lg-2  ms-3" href="{{ route('townshipDashboard') }}" style="padding:0px;margin:0px">
                    @if($isEnableServer)
                    <img src="/public/NFPEMS.png" alt="NFPE logo" style="width: 150px;">
                    @else
                    <img src="/NFPEMS.png" alt="NFPE logo" style="width: 150px;">
                    @endif
                </a>
                @endif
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
                    <ul class="navbar-nav d-block mt-1">
                        <li class="nav-item">
                            <form action="{{ route('sessionYear.browse') }}" method="POST" id="navbarSetSessionForm" class="d-flex justify-content-between align-items-center">
                            @csrf
                                @php
                                    $currentBrowseId = session('browse_session_id', $latest_school_session->id ?? null);
                                    $currentBrowseName = session('browse_session_name', $latest_school_session->session_name ?? '');
                                    $isPrevious = $currentBrowseId != ($latest_school_session->id ?? null);
                                @endphp
                               <div class="d-flex align-items-center gap-2">
                                @if($isPrevious)
                                    <p class="mb-0 text-nowrap d-md-block d-none">@lang('localizationkeys.PreviousAcademicSessions')</p>
                                @else
                                    <p class="mb-0 text-nowrap d-md-block d-none">@lang('localizationkeys.CurrentAcademicSession')</p>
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
                    <div class="mt-3 ms-3 d-none d-md-block">@include('banner-session-message')</div>
                <button class="navbar-toggler" type="button" data-bs-toggle="offcanvas" data-bs-target="#leftMenu"
                    aria-controls="leftMenu" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="navbarSupportedContent">
                   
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
                                        <i class="bi bi-key me-2"></i> Change Password
                                    </a>
                                    <a class="dropdown-item logout-btn" href="javascript:void(0)"
                                    data-bs-toggle="modal" data-bs-target="#logoutConfirmModal">
                                        <i class="bi bi-door-open me-2"></i> Logout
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
    {{-- Logout Confirmation Modal --}}
<div class="modal fade" id="logoutConfirmModal" tabindex="-1" aria-hidden="true">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
            </div>
            <div class="modal-body">
                @lang('localizationkeys.ConfirmLogout')
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                    @lang('localizationkeys.ConfirmNo')
                </button>
                <a class="btn btn-danger" href="{{ route('logout') }}">@lang('localizationkeys.ConfirmYes')</a>
            </div>
        </div>
    </div>
</div>
</body>
</html>