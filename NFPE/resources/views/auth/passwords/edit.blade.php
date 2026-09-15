@extends('layouts.app')

@section('content')
    <div class="container_fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row ">
                    <div class="col p-4">
                        <p class=" mb-3 fw-bold" style="font-size:20px"> @lang('localizationkeys.ChangePassword')</p>
                        @include('session-messages')
                        <div class="col-12 col-md-6 border p-3 shadow-sm bg-white">
                            <form action="{{route('password.update')}}" method="POST">
                                @csrf
                                <div class="mb-3">
                                    <label class="form-label">@lang('localizationkeys.OldPassword')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div style="position:relative;">
                                        <input class="my-form-control" id="old_password" name="old_password" type="password"
                                            placeholder="@lang('localizationkeys.OldPassword')">

                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="old_password"
                                            style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="form-label">@lang('localizationkeys.NewPassword')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div style="position: relative">
                                        <input class="my-form-control" id="new_password" name="new_password" type="password"
                                            placeholder="@lang('localizationkeys.NewPassword')">
                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="new_password"
                                            style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <label class="form-label">@lang('localizationkeys.ConfirmNewPassword')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div style="position: relative">
                                        <input class="my-form-control" id="confirm_password"
                                            name="new_password_confirmation" type="password"
                                            placeholder="@lang('localizationkeys.ConfirmNewPassword')">

                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="confirm_password"
                                            style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                    </div>
                                </div>
                                <button type="submit" class="btn btn-outline-primary"><i class="bi bi-check2"></i>
                                    Save</button>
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
            document.querySelectorAll(".toggle-password").forEach(function (icon) {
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