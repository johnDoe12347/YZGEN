@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                {{-- Header --}}
                <div class="d-flex justify-content-between align-items-center mb-4">
                    <p class="fw-bold mb-0" style="font-size:20px;">
                        @lang('localizationkeys.ResetPassword')
                    </p>
                    <div class="d-flex gap-2 me-3">
                        <button type="submit" form="resetform" class="btn btn-outline-primary px-3">
                            <i class="fa-solid fa-check"></i>
                            @lang('localizationkeys.Save')
                        </button>

                        <a href="{{ url()->previous() }}" class="btn btn-outline-danger px-3">
                            <i class="fa-solid fa-xmark"></i>
                            @lang('localizationkeys.Cancel')
                        </a>
                    </div>
                </div>
                <div class=" shadow-sm rounded-4 bg-white-10 p-3" style="font-size: 16px">
                    {{-- Card --}}
                    <div class="row px-4 py-3">

                        <form action="{{ route('users.resetpwd', $user->id) }}" method="POST" id="resetform">
                            @csrf
                            <div class="row">
                                {{-- First Name --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Name')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="first_name"
                                        class="form-control @error('first_name') is-invalid @enderror"
                                        value="{{ old('first_name', $user->first_name) }}" disabled>
                                    @error('first_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Last Name --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Email')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="email"
                                        class="form-control @error('email') is-invalid @enderror"
                                        value="{{ old('email', $user->email) }}" disabled>
                                    @error('email')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>

                            <div class="row">
                                {{-- Username --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.UserName')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="username"
                                        class="form-control @error('username') is-invalid @enderror"
                                        value="{{ old('username', $user->username) }}" disabled>
                                    @error('username')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Phone --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.PhoneNumber')</label>
                                    <input type="text" name="phone"
                                        class="form-control @error('phone') is-invalid @enderror"
                                        value="{{ old('phone', $user->phone) }}" disabled>
                                    @error('phone')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            {{-- Username & Password --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Password')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                        <input type="password" id="password" name="password"
                                            class="school-form-control w-100 pe-5" placeholder="Password" required>
                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="password"
                                            style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                        @error('password')
                                            <div class="invalid-feedback">{{ $message }}</div>
                                        @enderror
                                    </div>
                                </div>
                                {{-- Confirm Password & Phone --}}
                                <div class="col-12 col-lg-6 mb-3">
                                        <label class="form-label fw-semibold">
                                            @lang('localizationkeys.ConfirmPassword')
                                            <sup><i class="bi bi-asterisk text-danger"></i></sup>
                                        </label>

                                        <div class="position-relative">
                                            <input type="password" id="password_confirmation" name="password_confirmation"
                                                class="school-form-control w-100 pe-5 @error('password_confirmation') is-invalid @enderror"
                                                placeholder="Confirm Password" required>

                                            <i class="fa-solid fa-eye-slash toggle-password" data-target="password_confirmation"
                                                style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                            </i>
                                        </div>

                                        {{-- ERROR shows here --}}
                                        @error('password_confirmation')
                                            <div class="invalid-feedback d-block">{{ $message }}</div>
                                        @enderror

                                        {{-- Live message --}}
                                        <small id="passwordMatchMsg"></small>
                                    </div>
                            </div>

                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        document.addEventListener("DOMContentLoaded", function () {

            document.querySelectorAll(".toggle-password").forEach(function (icon) {

                icon.addEventListener("click", function () {

                    const input = document.getElementById(this.dataset.target);
                    if (!input) return;

                    if (input.type === "password") {
                        // SHOW password
                        input.type = "text";
                        this.className = "fa-solid fa-eye toggle-password";
                    } else {
                        // HIDE password
                        input.type = "password";
                        this.className = "fa-solid fa-eye-slash toggle-password";
                    }

                });

            });

        });

    </script>

@endsection