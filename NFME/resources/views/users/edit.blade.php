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
                        <a href="{{ route('users.list') }}">
                            <button type="button" class="px-3 btn btn-outline-danger btn-sm normal-btn">
                                @lang('localizationkeys.Cancel01')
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
                                    <label class="form-label fw-semibold">@lang('localizationkeys.StaffName')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <input type="text" name="first_name"
                                        class="school-form-control @error('first_name') is-invalid @enderror"
                                        value="{{ old('first_name', $user->first_name) }}" required>
                                    @error('first_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Last Name --}}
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
                                {{-- region --}}
                                <div class="col-12 col-lg-6 mb-3" id="regionDiv">
                                    <label for="division"
                                        class="form-label fw-semibold">@lang('localizationkeys.RegionStates')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="division" id="regions_state_id"
                                        class="form-select @error('division') is-invalid @enderror ">
                                        <option value="">@lang('localizationkeys.SelectRegionStates')</option>
                                        @foreach($regions as $region)
                                            <option value="{{ $region->id }}" {{ old('division', $user->division) == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('division')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>
                            <div class="row">
                                {{-- Division --}}
                                <div class="col-12 col-lg-6 mb-3" id="distinctDiv">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Distincts')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="distinct_geo" id="distinctSelect"
                                        class="form-select @error('distinct_geo') is-invalid @enderror" required>
                                        <option value="">@lang('localizationkeys.SelectDistinct')</option>
                                        @foreach($divisions as $division)
                                            <option value="{{ $division->id }}" {{ old('distinct_geo', $user->distinct_geo) == $division->id ? 'selected' : '' }}>
                                                {{ $division->distinct_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('distinct_geo')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Township --}}
                                <div class="col-12 col-lg-6 mb-3" id="townshipDiv">
                                    <label class="form-label fw-semibold">@lang('localizationkeys.Township')<sup><i
                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                    <select name="township_id" id="townshipSelect"
                                        class="form-select @error('township_id') is-invalid @enderror" required>
                                        <option value="">@lang('localizationkeys.SelectTownship')</option>
                                        @foreach($townships as $township)
                                            <option value="{{ $township->id }}" {{ old('township_id', $user->township_id) == $township->id ? 'selected' : '' }}>
                                                {{ $township->township_name }}
                                            </option>
                                        @endforeach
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
                townshipSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectTownship')</option>';

                if (!regionId) return;

                fetch(`/distincts-by-region?region_id=${regionId}`)
                    .then(res => res.json())
                    .then(data => {
                        distinctSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectDistinct')</option>';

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
                    townshipSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectTownship')</option>';
                    return;
                }

                fetch('/townships-by-distinct/' + distinctId)
                    .then(res => res.json())
                    .then(data => {
                        townshipSelect.innerHTML = '<option value="">@lang('localizationkeys.SelectTownship')</option>';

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

           function toggleLocationFields() {
            const role = roleSelect.value;

            // Reset required
            regionSelect.required = false;
            distinctSelect.required = false;
            townshipSelect.required = false;

            regionSelect.disabled = true;
            distinctSelect.disabled = true;
            townshipSelect.disabled = true;

            regionDiv.style.display = "none";
            distinctDiv.style.display = "none";
            townshipDiv.style.display = "none";

                if (role === "Admin" || role === "Staff" || role === "HeadOffice") {

                    regionSelect.value = "";

                    distinctSelect.innerHTML = `<option value="">@lang('localizationkeys.SelectDistinct')</option>`;
                    townshipSelect.innerHTML = `<option value="">@lang('localizationkeys.SelectTownship')</option>`;

                } else if (role === "DistinctUserRole") {

                    regionDiv.style.display = "block";
                    distinctDiv.style.display = "block";

                    // Enable
                    regionSelect.disabled = false;
                    distinctSelect.disabled = false;

                    // Required
                    regionSelect.required = true;
                    distinctSelect.required = true;

                    //  Reload distinct if region already selected
                    if (regionSelect.value) {
                        regionSelect.dispatchEvent(new Event('change'));
                    }

                } else if (role === "TownshipUserRole") {

                    regionDiv.style.display = "block";
                    distinctDiv.style.display = "block";
                    townshipDiv.style.display = "block";

                    // Enable all
                    regionSelect.disabled = false;
                    distinctSelect.disabled = false;
                    townshipSelect.disabled = false;

                    // Required
                    regionSelect.required = true;
                    distinctSelect.required = true;
                    townshipSelect.required = true;

                    if (regionSelect.value) {
                        regionSelect.dispatchEvent(new Event('change'));
                    }

                    if (distinctSelect.value) {
                        distinctSelect.dispatchEvent(new Event('change'));
                    }
                }
            }
    toggleLocationFields();

    roleSelect.addEventListener("change", toggleLocationFields);

        });
    </script>
@endsection