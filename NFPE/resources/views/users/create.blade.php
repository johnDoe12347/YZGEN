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
                        <a href="{{ route('users.list') }}" class="btn btn-outline-danger btn-sm px-3 normal-btn">
                            @lang('localizationkeys.Cancel01')
                        </a>
                    </div>
                </div>
                @include('session-messages')
                <div class=" shadow-sm rounded-4 bg-white-10 p-3" style="font-size: 16px">
                    {{-- Card --}}
                    <div class="row px-4 py-3">
                        <form action="{{ route('users.store') }}" method="POST" id="userForm">
                            @csrf
                            {{-- First & Last Name --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Name')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="first_name" value="{{ old('first_name') }}"
                                        class="school-form-control @error('first_name') is-invalid @enderror"
                                        placeholder="Enter User Name">
                                    @error('first_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Email')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="email" value="{{ old('email') }}"
                                        class="school-form-control @error('email') is-invalid @enderror"
                                        placeholder="Enter your email">
                                    @error('email')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            {{-- Username & Password --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.UserName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="username" value="{{ old('username') }}" class="school-form-control @error('username') is-invalid @enderror" placeholder="Enter username" autocomplete="off" id="txtusername">
                                    @error('username')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.PhoneNumber')</label>
                                    <input type="number" name="phone" value="{{ old('phone') }}"
                                        class="school-form-control @error('phone') is-invalid @enderror"
                                        placeholder="Enter your PhoneNumber">
                                    @error('phone')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            {{-- Confirm Password & Phone --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Password')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                        <input type="password" id="password" name="password"
                                            class="school-form-control w-100 pe-5" placeholder="Enter your password" autocomplete="new-password">
                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="password"
                                            style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                        @error('password')
                                            <div class="invalid-feedback">{{ $message }}</div>
                                        @enderror
                                    </div>
                                </div>
                                <div class="col-12 col-lg-6 mb-3">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.ConfirmPassword')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <div class="position-relative">
                                        <input type="password" id="password_confirmation" name="password_confirmation"  class="school-form-control w-100 pe-5" placeholder="Confirm Password">
                                        <i class="fa-solid fa-eye-slash toggle-password" data-target="password_confirmation" style="position:absolute; right:15px; top:50%; transform:translateY(-50%); cursor:pointer; color:#6c757d;">
                                        </i>
                                        @error('password_confirmation')
                                            <div class="invalid-feedback">{{ $message }}</div>
                                        @enderror
                                    </div>
                                </div>
                            </div>
                            {{-- Role --}}
                            <div class="row">
                                <div class="mb-3 col-lg-6">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Role')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="role" id="roleSelect"
                                        class="form-select @error('role') is-invalid @enderror">
                                        <option value="">Select Role</option>
                                        @foreach($roles as $role)
                                            <option value="{{ $role->name }}" {{ old('role') == $role->name ? 'selected' : '' }}>
                                                {{ $role->name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('role')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                                <div class="col-12 col-lg-6 mb-3" id="regionDiv">
                                    <label for="division"
                                        class="form-label fw-semibold">@lang('localizationkeys.RegionStates')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="division" id="regions_state_id"
                                        class="form-select @error('division') is-invalid @enderror">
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
                                    <select name="distinct_geo" id="distinctSelect" class="form-select @error('distinct_geo') is-invalid @enderror" required>
                                        <option value="">@lang('localizationkeys.SelectDistinct')</option>
                                        @foreach($divisions as $division)
                                            <option value="{{ $division->id }}" {{ old('distinct_geo') == $division->id ? 'selected' : '' }}>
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
                                    <select name="township_id" id="townshipSelect" class="form-select @error('township_id') is-invalid @enderror">
                                        <option value="">@lang('localizationkeys.SelectTownship')</option>
                                    </select>
                                    @error('township_id')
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

    {{-- Township AJAX --}}
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const regionSelect = document.getElementById('regions_state_id');
            const distinctSelect = document.getElementById('distinctSelect');
            const townshipSelect = document.getElementById('townshipSelect');
            const roleSelect = document.getElementById("roleSelect");
            const distinctDiv = document.getElementById("distinctDiv");
            const townshipDiv = document.getElementById("townshipDiv");
            const regionDiv = document.getElementById("regionDiv");

            // =========================
            // Region → Distinct
            // =========================
            regionSelect.addEventListener('change', function () {
                const regionId = this.value;
                distinctSelect.innerHTML = '<option value="">Loading...</option>';
                townshipSelect.innerHTML = '<option value="">Select Distinct First</option>';
                if (!regionId) return;
                fetch(`/distincts-by-region?region_id=${regionId}`)
                    .then(res => res.json())
                    .then(data => {
                        distinctSelect.innerHTML = '<option value="">Select Distinct</option>';

                        data.forEach(d => {
                            distinctSelect.innerHTML += `<option value="${d.id}">${d.distinct_name}</option>`;
                        });

                        // Restore old distinct
                        @if(old('distinct_geo'))
                            distinctSelect.value = "{{ old('distinct_geo') }}";
                            distinctSelect.dispatchEvent(new Event('change'));
                        @endif
                })
                    .catch(() => {
                        distinctSelect.innerHTML = '<option value="">Error loading distinct</option>';
                    });
            });

            // =========================
            // Distinct → Township
            // =========================
            distinctSelect.addEventListener('change', function () {
                const distinctId = this.value;
                townshipSelect.innerHTML = '<option value="">Loading...</option>';
                if (!distinctId) {
                    townshipSelect.innerHTML = '<option value="">Select Township</option>';
                    return;
                }
                fetch(`/camp-townships-by-distinct?distinct_id=${distinctId}`)
                    .then(res => res.json())
                    .then(data => {
                        townshipSelect.innerHTML = '<option value="">Select Township</option>';

                        data.forEach(t => {
                            townshipSelect.innerHTML += `<option value="${t.id}">${t.township_name}</option>`;
                        });

                        // Restore old township
                        @if(old('township_id'))
                            townshipSelect.value = "{{ old('township_id') }}";
                        @endif
                })
                    .catch(() => {
                        townshipSelect.innerHTML = '<option value="">Error loading townships</option>';
                    });
            });

            // =========================
            // Toggle Password Show/Hide
            // =========================
            document.querySelectorAll(".toggle-password").forEach(function (icon) {
                icon.addEventListener("click", function () {
                    const input = document.getElementById(this.dataset.target);
                    if (!input) return;

                    if (input.type === "password") {
                        input.type = "text";
                        this.className = "fa-solid fa-eye toggle-password";
                    } else {
                        input.type = "password";
                        this.className = "fa-solid fa-eye-slash toggle-password";
                    }
                });
            });
            // =========================
            // Role → Show/Hide Fields
            // =========================
            function toggleLocationFields() {
                const role = roleSelect.value;
                // Reset required
                distinctSelect.required = false;
                townshipSelect.required = false;
                regionSelect.required = false

                if (role === "Admin" || role === "Staff" || role === "HeadOffice" ) {
                    distinctDiv.style.display = "none";
                    townshipDiv.style.display = "none";
                    regionDiv.style.display = "none";

                } else if (role === "DistinctUserRole") {
                    regionDiv.style.display = "block"
                    distinctDiv.style.display = "block";
                    townshipDiv.style.display = "none";
                    regionSelect.required = true;
                    distinctSelect.required = true;

                } else if (role === "TownshipUserRole") {
                    regionDiv.style.display = "block"
                    distinctDiv.style.display = "block";
                    townshipDiv.style.display = "block";
                    regionSelect.required = true;
                    distinctSelect.required = true;
                    townshipSelect.required = true;

                } else {
                    regionDiv.style.display = "none"
                    distinctDiv.style.display = "none";
                    townshipDiv.style.display = "none";
                }
            }
            // Run on load
            toggleLocationFields();
            // Run on role change
            roleSelect.addEventListener("change", toggleLocationFields);
        });
    </script>

@endsection