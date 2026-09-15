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
                    <a href="{{ route('users.list') }}"
                       class="btn btn-outline-danger btn-sm px-3 normal-btn">
                        @lang('localizationkeys.Cancel01')
                    </a>
                </div>
            </div>
            @include('session-messages')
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
                                <label class="form-label fw-semibold">@lang('localizationkeys.StaffName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" name="first_name"
                                    value="{{ old('first_name') }}"
                                    class="school-form-control @error('first_name') is-invalid @enderror" placeholder="Enter Staff Name"
                                    >
                                @error('first_name')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Email')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" name="email"
                                    value="{{ old('email') }}"
                                    class="school-form-control @error('email') is-invalid @enderror" placeholder="Enter  email"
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
                                    class="school-form-control @error('phone') is-invalid @enderror"  placeholder="Enter phone number">
                                @error('phone')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                        </div>
                        {{-- Confirm Password & Phone --}}
                        <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold">@lang('localizationkeys.UserPwd')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                        <input type="password"
                                            id="password"
                                            name="password"
                                            class="school-form-control w-100 pe-5"
                                            placeholder="Enter password"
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
                                        <input type="password"
                                            id="password_confirmation"
                                            name="password_confirmation"
                                            class="school-form-control w-100 pe-5"
                                            placeholder="Confirm Password"
                                            autocomplete="new-password"
                                            >
                                        <i class="fa-solid fa-eye-slash toggle-password"
                                        data-target="password_confirmation"
                                        style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                        @error('password_confirmation')
                                            <div class="invalid-feedback">{{ $message }}</div>
                                        @enderror
                                    </div>
                                </div>
                            
                        </div>
                        {{-- Role --}}
                        <div class="row">
                        <div class="col-12 col-lg-6 mb-3">
                            <label class="form-label fw-semibold">@lang('localizationkeys.Role')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                            <select name="role" id="roleSelect" class="form-select @error('role') is-invalid @enderror" >
                                <option value="">Select Role</option>
                                @foreach($roles as $role)
                                    <option value="{{ $role->name }}"
                                        {{ old('role') == $role->name ? 'selected' : '' }}>
                                        {{ $role->name }}
                                    </option>
                                @endforeach
                            </select>
                            @error('role')
                                <div class="invalid-feedback">{{ $message }}</div>
                            @enderror
                        </div>
                        <div class="col-12 col-lg-6 mb-3" id="regions">
                                    <label for="division"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.RegionStates')<i class="bi bi-asterisk text-danger"></i></label>
                                    <select name="division" id="division"
                                        class="form-select @error('division') is-invalid @enderror text-14"
                                        required>
                                        <option value="">@lang('localizationkeys.SelectRegionStates')</option>
                                        @foreach($regions as $region)
                                            <option value="{{ $region->id }}" {{ old('division') == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('division')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div> 
                            </div>

                        {{-- Division & Township --}}
                        <div class="row">
                            
                            <div class="col-12 col-lg-6 mb-3" id="distinctDiv">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Distincts')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <select name="distinct_geo"
                                        id="distinctSelect"
                                        class="form-select @error('distinct_geo') is-invalid @enderror"
                                        required>
                                    <option value="">@lang('localizationkeys.SelectDistinct')</option>
                                    @foreach($divisions as $division)
                                        <option value="{{ $division->id }}"
                                            {{ old('distinct_geo') == $division->id ? 'selected' : '' }}>
                                            {{ $division->distinct_name }}
                                        </option>
                                    @endforeach
                                </select>
                                @error('distinct_geo')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="col-12 col-lg-6 mb-3" id="townshipDiv">
                                <label class="form-label fw-semibold">@lang('localizationkeys.Township')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <select name="township_id"
                                        id="townshipSelect"
                                        class="form-select @error('township_id') is-invalid @enderror">
                                    <option value="">@lang('localizationkeys.SelectTownship')</option>
                                </select>
                                @error('township_id')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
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
document.getElementById('division').addEventListener('change', function () {
    let regionId = this.value;
    let distinctSelect = document.getElementById('distinctSelect');
    let townshipSelect = document.getElementById('townshipSelect');
    distinctSelect.innerHTML = '<option value="">Loading...</option>';
    townshipSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectTownship')</option>';

    if (regionId) {
        fetch(`/distincts-by-region?region_id=${regionId}`)
            .then(response => response.json())
            .then(data => {

                distinctSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectDistinct')</option>';

                data.forEach(function (distinct) {
                    distinctSelect.innerHTML += `
                        <option value="${distinct.id}">
                            ${distinct.distinct_name}
                        </option>`;
                });

            })
            .catch(() => {
                distinctSelect.innerHTML = '<option value="">Error loading distinct</option>';
            });
    } else {
        distinctSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectDistinct')</option>';
    }
});

document.getElementById('distinctSelect').addEventListener('change', function () {

    let distinctId = this.value;
    let townshipSelect = document.getElementById('townshipSelect');

    townshipSelect.innerHTML = '<option value="">Loading...</option>';

    if (distinctId) {
        fetch('/townships-by-distinct/' + distinctId)
            .then(response => response.json())
            .then(data => {

                townshipSelect.innerHTML =
                    '<option value="">@lang('localizationkeys.SelectTownship')</option>';

                data.forEach(function (township) {
                    townshipSelect.innerHTML +=
                        `<option value="${township.id}">
                            ${township.township_name}
                        </option>`;
                });
            })
            .catch(() => {
                townshipSelect.innerHTML =
                    '<option value="">Error loading townships</option>';
            });
    } else {
        townshipSelect.innerHTML =
            '<option value="">@lang('localizationkeys.SelectTownship')</option>';
    }

});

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

document.addEventListener("DOMContentLoaded", function () {
    const roleSelect = document.getElementById("roleSelect");
    const regionsDiv = document.getElementById("regions");
    const distinctDiv = document.getElementById("distinctDiv");
    const townshipDiv = document.getElementById("townshipDiv");
    const divisionSelect = document.getElementById("division");
    const distinctSelect = document.getElementById("distinctSelect");
    const townshipSelect = document.getElementById("townshipSelect");

    function toggleLocationFields() {
        const role = roleSelect.value;

        divisionSelect.required = false;
        distinctSelect.required = false;
        townshipSelect.required = false;

        if (role === "Admin" || role === "Staff" || role === "HeadOffice") {
            regionsDiv.style.display = "none";
            distinctDiv.style.display = "none";
            townshipDiv.style.display = "none";

        } else if (role === "DistinctUserRole") {
            regionsDiv.style.display = "block";
            distinctDiv.style.display = "block";
            townshipDiv.style.display = "none";
            divisionSelect.required = true;
            distinctSelect.required = true;

        } else if (role === "TownshipUserRole") {
            regionsDiv.style.display = "block";
            distinctDiv.style.display = "block";
            townshipDiv.style.display = "block";
            divisionSelect.required = true;
            distinctSelect.required = true;
            townshipSelect.required = true;

        } else {
            regionsDiv.style.display = "none";
            distinctDiv.style.display = "none";
            townshipDiv.style.display = "none";
        }
    }
    toggleLocationFields();
    roleSelect.addEventListener("change", toggleLocationFields);
});
</script>

@endsection