<!DOCTYPE html>
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">

<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>SMS</title>
    <link href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700&display=swap" rel="stylesheet">
    <!-- Font Awesome for eye icon -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <!-- jQuery -->
    {{--
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script> --}}
    <script src="{{ asset('js/jquery-3.6.0.min.js') }}"></script>
    <!-- Tailwind CSS -->
    <script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>
</head>

<body>
    @php
        $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
        $isEnableServer = env('IS_ENABLE_SERVER', false);
        if ($isEnableServer) {
            $logoPath = $imagePathPrefix . '/LoginLogo.png';
            $backgroundPath = $imagePathPrefix . '/Login.svg';
        } else {
            $logoPath = '/LoginLogo.png';
            $backgroundPath = '/Login.svg';
        }
    @endphp
    <div class="w-full h-screen flex flex-col items-center md:items-start justify-center bg-cover md:bg-center bg-left bg-no-repeat"
        style="background-image: url('{{ $backgroundPath }}')">
        <div class="flex flex-col justify-center items-center gap-y-2 md:gap-y-5 md:translate-x-[20%]">
            <img src="{{ $logoPath }}" alt="Login_Avatar" class="w-[200px] md:w-[350px] rounded-full" />
            <p class="text-2xl md:text-6xl  text-white font-bold">Welcome</p>
            <p class="text-xl md:text-5xl  text-white font-bold">School Management System</p>
            <div class="signin flex flex-col justify-center items-center">
                <h5 class="text-danger">{{ session('error') }}</h5>
                @if ($err)
                    <h5 style="color: red;">{{ $err }}</h5>
                @endif
                <form action=" {{ route('login.process') }}" method="post">
                    @csrf
                    <div class="mb-4">
                        <input type="text" name="username" placeholder="Enter your username"
                            class="w-full p-2 md:p-3 text-xs md:text-lg rounded-lg bg-white outline-none" required />
                    </div>
                    <div class="relative mb-4">
                        <input type="password" name="password" id="password" placeholder="Enter your password"
                            class="w-full p-2 md:p-3 text-xs md:text-lg rounded-lg bg-white outline-none pr-12"
                            required />

                        <span class="absolute right-5 top-1/2 -translate-y-1/2 cursor-pointer"
                            onclick="togglePassword()">
                            <i id="eye-icon" class="fa-solid fa-eye"></i>
                        </span>
                    </div>

                    <div class="checkbox flex justify-between items-center w-full mb-4">
                        <div>
                            <input type="checkbox" id="myCheckbox">
                            <label for="myCheckbox" class="checkbox-label text-white text-xs ">Remember me</label>
                        </div>
                    </div>
                    <button type="submit"
                        class="button bg-[#FFC42A] px-4 py-2 rounded-sm w-full text-xs md:text-lg">Sign in</button>
                    <span id="loader"></span>
                </form>
            </div>
        </div>
    </div>
    <script>
        function togglePassword() {
        const password = document.getElementById("password");
        const icon = document.getElementById("eye-icon");

        if (password.type === "password") {
            password.type = "text";
            icon.classList.remove("fa-eye-slash");
            icon.classList.add("fa-eye");
        } else {
            password.type = "password";
            icon.classList.remove("fa-eye");
            icon.classList.add("fa-eye-slash");
        }
    }
        $(document).ready(function () {
            $('.button').click(function () {
                $(this).css({
                    'padding': '0.9rem 1rem',
                    'border-radius': '20px',
                    'border': 'none',
                    'outline': 'none',
                    'cursor': 'pointer',
                    'font-size': '1rem'
                });
                $('#loader').css({
                    'display': "block"
                });
            });
            var session = "{{ session('error') }}";
            if (session) {
                $('.text-danger').css({
                    'color': 'red'
                });
            }
        });
    </script>
</body>

</html>