@extends('layouts.app')

@section('content')
    <div class="container_fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-2">
                    <div class="col p-4">
                        <h1 class="display-6 mb-3"><i class="bi bi-journal-medical"></i> @lang('localizationkeys.ChangePassword')</h1>
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="{{route('dashboard')}}">Home</a></li>
                                <li class="breadcrumb-item active" aria-current="page">Change Password</li>
                            </ol>
                        </nav>
                        @include('session-messages')
                        <div class="col-12 col-md-6 border p-3 shadow-sm">
                        <form action="{{route('password.update')}}" method="POST">
                        @csrf

                        <!-- Old Password -->
                        <div class="mb-3">
                            <label class="form-label">@lang('localizationkeys.OldPassword')</label>
                            <div class="position-relative">
                                <input class="school-form-control w-100 pe-5"
                                    id="old_password"
                                    name="old_password"
                                    type="password"
                                    placeholder="@lang('localizationkeys.OldPassword')">

                                <i class="fa-solid fa-eye-slash toggle-password"
                                    data-target="old_password"
                                    style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                </i>
                            </div>
                        </div>

                        <!-- New Password -->
                        <div class="mb-3">
                            <label class="form-label">@lang('localizationkeys.NewPassword')</label>

                            <div class="position-relative">
                                <input class="school-form-control w-100 pe-5"
                                    id="new_password"
                                    name="new_password"
                                    type="password"
                                    placeholder="@lang('localizationkeys.NewPassword')">

                                <i class="fa-solid fa-eye-slash toggle-password"
                                    data-target="new_password"
                                    style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                </i>
                            </div>
                        </div>

                        <!-- Confirm Password -->
                        <div class="mb-3">
                            <label class="form-label">@lang('localizationkeys.ConfirmNewPassword')</label>

                            <div class="position-relative">
                                <input class="school-form-control w-100 pe-5"
                                    id="new_password_confirmation"
                                    name="new_password_confirmation"
                                    type="password"
                                   placeholder="@lang('localizationkeys.ConfirmNewPassword')">

                                <i class="fa-solid fa-eye-slash toggle-password"
                                    data-target="new_password_confirmation"
                                    style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                </i>
                            </div>
                        </div>

                        <button type="submit" class="btn btn-outline-primary">
                        <i class="bi bi-check2"></i> Save
                        </button>                        
                        <a href="{{ route('dashboard') }}" class="btn btn-outline-secondary">
                            Cancel
                        </a>
                        </form>
                        </div>
                    </div>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>

<script>
    document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll(".toggle-password").forEach(function(icon) {

        icon.addEventListener("click", function () {

            const input = document.getElementById(this.dataset.target);

            if (input.type === "password") {
                input.type = "text";
                this.classList.remove("fa-eye-slash");
                this.classList.add("fa-eye");
            } else {
                input.type = "password";
                this.classList.remove("fa-eye");
                this.classList.add("fa-eye-slash");
            }

        });

    });

});
</script>
@endsection