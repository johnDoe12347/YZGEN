<!DOCTYPE html>
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp
<html lang="{{ str_replace('_', '-', app()->getLocale()) }}">

<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>NFMEMS</title>
    <!-- Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700&display=swap" rel="stylesheet">
    <!-- Font Awesome -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <!-- Tailwind -->
    <script src="https://cdn.jsdelivr.net/npm/@tailwindcss/browser@4"></script>
</head>

<body>
    @if ($isEnableServer)
    <div
        class="w-full h-screen flex flex-col items-center md:items-start justify-center bg-cover bg-no-repeat bg-left md:bg-center bg-[url('/public/ME_Mobile_Login.svg')] md:bg-[url('/public/ME_Tablet_Login.svg')] lg:bg-[url('/public/Login.svg')]">
    @else
    <div
        class="w-full h-screen flex flex-col items-center md:items-start justify-center bg-cover bg-no-repeat bg-left md:bg-center bg-[url('/ME_Mobile_Login.svg')] md:bg-[url('/ME_Tablet_Login.svg')] lg:bg-[url('/Login.svg')]">
    @endif
        <div class="flex flex-col justify-center items-center gap-y-5 lg:gap-y-5 lg:translate-x-[40%] md:translate-x-[76%] md:mt-100 lg:mt-0 mt-60">

            @if ($isEnableServer)
             <img src="/public/LoginLogo.png" alt="Login_Avatar" class="w-[200px] md:w-[350px] rounded-full hidden lg:block" />
            @else
             <img src="/LoginLogo.png" alt="Login_Avatar" class="w-[200px] md:w-[350px] rounded-full hidden lg:block" />
            @endif

            <p class="text-2xl lg:text-6xl  text-white font-bold hidden lg:block" style="padding: 0px;margin:0px">Welcome </p>
            <p class="text-xl lg:text-5xl  text-white font-bold hidden lg:block" style="padding: 0px;margin:0px">NFMEMS</p>

            <div class="signin flex flex-col justify-center items-center">
                <h5 class="text-danger">{{ session('error') }}</h5>
                <form action="{{ route('login.process') }}" method="post">
                    @csrf
                    <div class="mb-4">
                        <input type="text" name="username" placeholder="Enter your username"
                            class="w-full p-2 md:p-3 text-xs md:text-lg rounded-lg bg-white outline-none" required />
                    </div>
                    <!-- PASSWORD WITH TOGGLE -->
                    <div class="relative input mb-4">
                        <input type="password" name="password" id="password" placeholder="Enter your password"
                            class="w-full p-2 md:p-3 text-xs md:text-lg rounded-lg bg-white outline-none pr-12"
                            required />

                        <span class="absolute right-3 top-1/2 transform -translate-y-1/2 cursor-pointer"
                            onclick="togglePassword()">
                            <i id="eye-icon" class="fas fa-eye-slash text-gray-600"></i>
                        </span>
                    </div>
                    <div class="checkbox flex justify-between items-center w-full mb-4">
                        <div>
                            <input type="checkbox" id="myCheckbox">
                            <label for="myCheckbox" class="checkbox-label text-white text-xs">Remember me</label>
                        </div>
                        <a href="#" class="text-white text-xs" hidden>Forgot password?</a>
                    </div>
                    <button type="submit"
                        class="button bg-[#FFC42A] px-4 py-2 rounded-sm w-full text-xs md:text-lg">Sign in</button>

                    <span id="loader"></span>
                </form>
            </div>
        </div>
    </div>

    <script>
        // Password Toggle
        function togglePassword() {
            const passwordInput = document.getElementById("password");
            const eyeIcon = document.getElementById("eye-icon");
            if (passwordInput.type === "password") {
                passwordInput.type = "text";
                eyeIcon.classList.add("fa-eye");
                eyeIcon.classList.remove("fa-eye-slash");
            } else {
                passwordInput.type = "password";
                eyeIcon.classList.remove("fa-eye");
                eyeIcon.classList.add("fa-eye-slash");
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
