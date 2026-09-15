@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="d-flex flex-wrap justify-content-between align-items-center mb-2">
                    <div>
                        <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.EditUser')</p>
                    </div>
                    <div class="d-flex gap-2 me-3">
                        <button type="button" class="px-3 btn btn-outline-primary btn-sm normal-btn"
                            onclick="document.getElementById('userForm').submit();">
                            @lang('localizationkeys.Save')
                        </button>
                        <a href="{{ url()->previous() }}">
                            <button type="button" class="px-3 btn btn-outline-danger btn-sm normal-btn">
                                @lang('localizationkeys.Cancel')
                            </button>
                        </a>
                    </div>
                </div>

                <div class="shadow-sm rounded-4 bg-white-10 p-3" style="font-size: 16px">
                    <div class="row px-4 py-3">
                        <form action="{{ route('users.update', $user->id) }}" method="POST" id="userForm">
                            @csrf
                            @method('PUT')
                            <div class="row">
                                {{-- First Name --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Name')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="first_name"
                                        class="school-form-control @error('first_name') is-invalid @enderror"
                                        value="{{ old('first_name', $user->first_name) }}" required>
                                    @error('first_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Email')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="email"
                                        class="school-form-control @error('email') is-invalid @enderror"
                                        value="{{ old('email', $user->email) }}" required>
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
                                        class="school-form-control @error('username') is-invalid @enderror"
                                        value="{{ old('username', $user->username) }}" required>
                                    @error('username')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Phone --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.PhoneNumber')</label>
                                    <input type="text" name="phone"
                                        class="school-form-control @error('phone') is-invalid @enderror"
                                        value="{{ old('phone', $user->phone) }}" required>
                                    @error('phone')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            {{-- Role --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Role')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="role" id="roleSelect"
                                        class="form-select @error('role') is-invalid @enderror" required>
                                        <option value="">Select Role</option>
                                        @foreach($roles as $role)
                                            <option value="{{ $role->name }}" {{ old('role', $user->role) == $role->name ? 'selected' : '' }}>
                                                {{ $role->name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('role')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
@endsection