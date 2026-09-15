@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row">
        @include('layouts.left-menu')

        <div class="col mt-4">
            {{-- Header --}}
            <div class="d-flex justify-content-between align-items-center mb-4">
                <p class="fw-bold mb-0" style="font-size:20px;">
                    @lang('localizationkeys.AddUsers')
                </p>
                <div class="d-flex gap-2 me-3">
                    <button type="submit" form="userForm" class="btn btn-outline-primary px-3 btn-sm normal-btn">
                        @lang('localizationkeys.Save')
                    </button>
                    <a href="{{ url()->previous() }}"
                       class="btn btn-outline-danger btn-sm px-3 normal-btn">
                        @lang('localizationkeys.Cancel')
                    </a>
                </div>
            </div>
            <div class=" shadow-sm rounded-4 bg-white-10 p-3" style="font-size: 16px">
                {{-- Card --}}
                <div class="row px-4 py-3">
                    <form action="{{ route('users.store') }}"
                        method="POST"
                        id="userForm">
                        @csrf
                        {{-- First & Last Name --}}
                        <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Name')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" name="first_name"
                                    value="{{ old('first_name') }}"
                                    class="school-form-control @error('first_name') is-invalid @enderror" placeholder="Enter User Name">
                                @error('first_name')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Email')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" name="email"
                                    value="{{ old('email') }}"
                                    class="school-form-control @error('email') is-invalid @enderror" placeholder="Enter your email"
                                    >
                                @error('email')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                        </div>

                        {{-- Username & Password --}}
                        <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.UserName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" name="username"
                                    value="{{ old('username') }}"
                                    class="school-form-control @error('username') is-invalid @enderror" placeholder="Enter username"
                                    >
                                @error('username')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.PhoneNumber')</label>
                                <input type="text" name="phone"
                                    value="{{ old('phone') }}"
                                    class="school-form-control @error('phone') is-invalid @enderror"  placeholder="Enter your PhoneNumber">
                                @error('phone')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                        </div>
                        {{-- Confirm Password & Phone --}}
                        <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Password')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                        <input type="password"
                                            id="password"
                                            name="password"
                                            class="school-form-control w-100 pe-5"
                                            placeholder="Enter your password"
                                            >
                                        <i class="fa-solid fa-eye-slash toggle-password"
                                        data-target="password"
                                        style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                        @error('password')
                                            <div class="invalid-feedback">{{ $message }}</div>
                                        @enderror
                                    </div>
                                </div>
                        <div class="col-12 col-lg-6 mb-3">
                             <label class="form-label fw-semibold">@lang('localizationkeys.ConfirmPassword')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                       <input type="password" id="password_confirmation" name="password_confirmation"
                                                class="school-form-control w-100 pe-5 @error('password_confirmation') is-invalid @enderror"
                                                placeholder="Confirm Password">
                                       <i class="fa-solid fa-eye-slash toggle-password" data-target="password_confirmation"
                                                style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                            </i>
                                       {{-- ERROR shows here --}}
                                        @error('password_confirmation')
                                            <div class="invalid-feedback d-block">{{ $message }}</div>
                                        @enderror

                                        {{-- Live message --}}
                                        <small id="passwordMatchMsg"></small>
                                    </div>
                           
                        </div>
                        <div class="row">
                        <div class="col-12 col-lg-6 mb-3">
                            <label class="form-label fw-semibold text-14">@lang('localizationkeys.Role')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                            <select name="role" id="roleSelect" class="form-select @error('role') is-invalid @enderror" >
                                <option value="">Select Role</option>
                                @foreach($roles as $role)
                                      <option value="{{ $role->name }}" {{ old('role')==$role->name ? 'selected' :
                                                    '' }}>
                                                    {{ $role->name }}
                                                </option>
                                @endforeach
                            </select>
                            @error('role')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                                </div>
                            </div>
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

    document.querySelectorAll(".toggle-password").forEach(function(icon) {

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