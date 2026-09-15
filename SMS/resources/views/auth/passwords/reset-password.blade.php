@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
        <div class="col-md-6 ps-3 pt-4 ">
            <h4>Reset Password</h4>

            @if(session('status'))
                <div class="alert alert-success">{{ session('status') }}</div>
            @elseif(session('error'))
                <div class="alert alert-danger">{{ session('error') }}</div>
            @endif
            @if ($errors->any())
                <div class="alert alert-danger">
                    <ul class="mb-0">
                        @foreach ($errors->all() as $error)
                            <li>{{ $error }}</li> 
                        @endforeach
                    </ul>
                </div>
            @endif

            <form method="POST" class="border p-3 shadow-sm bg-white-10 mt-3" action="{{ route('student.password.update', $student->id) }}">
                @csrf
                <div class="mb-3">
                    <label class="form-label">User Name</label>
                    <input type="text" class="form-control" value="{{ $student->username }}" readonly>
                </div>
                <div class="mb-3">
                <label class="form-label">New Password</label>
                <div class="position-relative">
                    <input type="password"
                        class="form-control"
                        id="newPassword"
                        name="new_password"
                        placeholder="Password must be at least 8 characters"
                        style="padding-right: 35px;"
                        required>

                    <i class="bi bi-eye-slash position-absolute"
                        id="toggleNewPassword"
                        style="top: 50%; right: 10px; transform: translateY(-50%); cursor: pointer;">
                    </i>
                </div>
            </div>
                    <div class="mb-3">
                    <label class="form-label">Confirm New Password</label>
                    <div class="position-relative">
                        <input type="password"
                            class="form-control"
                            id="confirmPassword"
                            name="new_password_confirmation"
                            placeholder="Re-enter your password"
                            style="padding-right: 35px;"
                            required>

                        <i class="bi bi-eye-slash position-absolute"
                            id="toggleConfirmPassword"
                            style="top: 50%; right: 10px; transform: translateY(-50%); cursor: pointer;">
                        </i>
                    </div>
                </div>
                <button type="submit" class="btn btn-primary" onclick="return confirm('Are you sure to reset password?')">Reset Password</button>
            </form>
        </div>
        </div>
    </div>
</div>
<script>
    function togglePassword(inputId, iconId) {
        const input = document.getElementById(inputId);
        const icon = document.getElementById(iconId);

        icon.addEventListener('click', function () {
            const type = input.getAttribute('type') === 'password' ? 'text' : 'password';
            input.setAttribute('type', type);

            this.classList.toggle('bi-eye');
            this.classList.toggle('bi-eye-slash');
        });
    }

    togglePassword('newPassword', 'toggleNewPassword');
    togglePassword('confirmPassword', 'toggleConfirmPassword');
</script>
@endsection
