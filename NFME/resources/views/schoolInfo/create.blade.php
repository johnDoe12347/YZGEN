@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="d-flex flex-wrap justify-content-between align-items-center mb-4">
                    <div>
                        <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.AddNewCamp')</p>
                    </div>
                    <div class="d-flex gap-2 me-3">
                        <button type="button" class="px-3 btn btn-outline-primary"
                            onclick="document.getElementById('schoolForm').submit();">
                            <i class="fa-solid fa-check"></i> @lang('localizationkeys.Save')
                        </button>

                        <a href="{{ route('school-infos.index') }}">
                            <button type="button" class="px-3 btn btn-outline-danger">
                                <i class="fa-solid fa-xmark"></i> @lang('localizationkeys.Cancel01')
                            </button>
                        </a>
                    </div>
                </div>
                @include('session-messages')
                <div class=" shadow-sm rounded-4 bg-white-10 p-3" style="font-size: 16px">

                    <div class="row px-4 py-3">
                        <form action="{{ route('school-infos.store') }}" method="POST" id="schoolForm">
                            @csrf
                            {{-- Region State and Organization --}}
                            <div class="row">
                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="school_organization" class="form-label fw-semibold text-14">
                                        @lang('localizationkeys.DepartmentAndOrganization')<i class="bi bi-asterisk text-danger"></i>
                                    </label>
                                    <select name="school_organization" id="school_organization"
                                        class="form-select @error('school_organization') is-invalid @enderror text-14"
                                        required>
                                        <option value="">@lang('localizationkeys.SelectDepartmentAndOrganization')</option>
                                        <option value="ဦးစီးဌာန" {{ old('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                            ဦးစီးဌာန
                                        </option>
                                        <option value="တိုင်းဒေသကြီးအစိုးရ" {{ old('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                            တိုင်းဒေသကြီးအစိုးရ
                                        </option>
                                        <option value="ကိုယ်ထူကိုယ်ထ" {{ old('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>
                                            ကိုယ်ထူကိုယ်ထ
                                        </option>
                                    </select>
                                    @error('school_organization')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="regions_state_id"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.RegionStates')<i class="bi bi-asterisk text-danger"></i></label>
                                    <select name="regions_state_id" id="regions_state_id"
                                        class="form-select @error('regions_state_id') is-invalid @enderror text-14"
                                        required>
                                        <option value="">@lang('localizationkeys.SelectRegionStates')</option>
                                        @foreach($regions as $region)
                                            <option value="{{ $region->id }}" {{ old('regions_state_id') == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                    @error('regions_state_id')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>                            
                            </div>

                            {{-- Distinct and Township --}}
                            <div class="row">
                                 <div class="col-12 col-lg-6 mb-3">
                                    <label for="regions_state_id"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.Distinct')<i class="bi bi-asterisk text-danger"></i></label>
                                    <select class="form-select text-14" id="inputDistinct" name="distinct_id" required>
                                        <option value="" selected disabled>@lang('localizationkeys.SelectDistinct')</option>
                                    </select>
                                    @error('distinct_id')
                                        <div class="text-danger">{{ $message }}</div>
                                    @enderror
                                </div>

                                {{-- Township --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="regions_state_id"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.Township')<i class="bi bi-asterisk text-danger"></i></label>
                                    <select class="form-select text-14" id="inputTownship" name="township_id" required>
                                        <option value="" selected disabled>@lang('localizationkeys.SelectTownship')</option>
                                    </select>
                                    @error('township_id')
                                        <div class="text-danger">{{ $message }}</div>
                                    @enderror
                                </div>
                               
                            </div>

                            {{-- City --}}
                            <div class="row">
                                {{-- <div class="col-12 col-lg-6 mb-3">
                                    <label for="regions_state_id"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.City')</label>
                                    <select class="form-select text-14" id="inputCity" name="city_id">
                                        <option value="" selected disabled>@lang('localizationkeys.SelectCity')</option>
                                    </select>
                                    @error('city_id')
                                        <div class="text-danger">{{ $message }}</div>
                                    @enderror
                                </div> --}}

                                {{-- School Name --}}
                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="school_name"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.CampName')<i class="bi bi-asterisk text-danger"></i></label>
                                    <input type="text" name="school_name" id="school_name"
                                        class="school-form-control @error('school_name') is-invalid @enderror text-14"
                                        value="{{ old('school_name') }}" placeholder="@lang('localizationkeys.Enter')"
                                        required>
                                    @error('school_name')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="address_detail"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.Address')<i class="bi bi-asterisk text-danger"></i></label>
                                    <textarea name="address_detail" id="address_detail"
                                        class="school-form-control @error('address_detail') is-invalid @enderror"
                                        placeholder="@lang('localizationkeys.Enter')" rows="3"
                                        required>{{ old('address_detail') }}</textarea>
                                    @error('address_detail')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div>

                            {{-- Contact Phone --}}
                            {{-- <div class="row">
                                <div class=" col-12 col-lg-6 mb-3">
                                    <label for="contact_phone_no"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.PhoneNumber')</label>
                                    <input type="text" name="contact_phone_no" id="contact_phone_no"
                                        class="school-form-control @error('contact_phone_no') is-invalid @enderror text-14"
                                        value="{{ old('contact_phone_no') }}" placeholder="@lang('localizationkeys.Enter')">
                                    @error('contact_phone_no')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>

                                
                                <div class="col-12 col-lg-6 mb-3">
                                    <label for="contact_email"
                                        class="form-label fw-semibold text-14">@lang('localizationkeys.Email')</label>
                                    <input type="email" name="contact_email" id="contact_email"
                                        class="school-form-control @error('contact_email') is-invalid @enderror"
                                        value="{{ old('contact_email') }}" placeholder="@lang('localizationkeys.Enter')">
                                    @error('contact_email')
                                        <div class="invalid-feedback">{{ $message }}</div>
                                    @enderror
                                </div>
                            </div> --}}

                            {{-- Address --}}
                            {{-- <div class="mb-3">
                                <label for="address_detail"
                                    class="form-label fw-semibold text-14">@lang('localizationkeys.Address')</label>
                                <textarea name="address_detail" id="address_detail"
                                    class="school-form-control @error('address_detail') is-invalid @enderror"
                                    placeholder="@lang('localizationkeys.Enter')" rows="3"
                                    required>{{ old('address_detail') }}</textarea>
                                @error('address_detail')
                                    <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div> --}}

                            {{-- Buttons --}}
                            {{-- <div class="d-flex justify-content-start mt-4">
                                <a href="{{ route('school-infos.index') }}" class="btn btn-secondary me-2">
                                    <i class="bi bi-arrow-left-circle"></i> @lang('localizationkeys.Back')
                                </a>
                                <button type="submit" class="btn btn-primary">
                                    <i class="bi bi-check-circle"></i> @lang('localizationkeys.Save')
                                </button>
                            </div> --}}
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {

            const regionSelect = document.getElementById('regions_state_id');
            const citySelect = document.getElementById('inputCity');
            const distinctSelect = document.getElementById('inputDistinct');
            const townshipSelect = document.getElementById('inputTownship');

            // Load Cities When Region Changes
            regionSelect.addEventListener('change', function () {
                const regionId = this.value;
                distinctSelect.innerHTML = '<option selected disabled>Select Distinct</option>';
                townshipSelect.innerHTML = '<option selected disabled>Select Distinct First</option>';

                fetch(`/distincts-by-region?region_id=${regionId}`)
                    .then(res => res.json())
                    .then(distincts => {
                        distinctSelect.innerHTML = '<option selected disabled>Select Distinct</option>';

                        distincts.forEach(distinct => {
                            distinctSelect.innerHTML += `<option value="${distinct.id}">${distinct.distinct_name}</option>`;
                        });

                        // If validation failed previously
                        @if(old('distinct_id'))
                            distinctSelect.value = "{{ old('distinct_id') }}";
                            distinctSelect.dispatchEvent(new Event('change'));
                        @endif
                                                                                                                                            });
            });

            // Load Townships When City Changes
            distinctSelect.addEventListener('change', function () {
                const distinctId = this.value;
                townshipSelect.innerHTML = '<option selected disabled>Loading townships...</option>';

                fetch(`/townships-by-distinct?distinct_id=${distinctId}`)
                    .then(res => res.json())
                    .then(townships => {
                        townshipSelect.innerHTML = '<option selected disabled>Select Township</option>';

                        townships.forEach(town => {
                            townshipSelect.innerHTML += `<option value="${town.id}">${town.township_name}</option>`;
                        });

                        @if(old('township_id'))
                            townshipSelect.value = "{{ old('township_id') }}";
                        @endif
                                                                                                                                            });
            });
            // Load city When township Changes
            townshipSelect.addEventListener('change', function () {
                const townshipId = this.value;
                citySelect.innerHTML = '<option selected disabled>Loading townships...</option>';

                fetch(`/cities-by-township?township_id=${townshipId}`)
                    .then(res => res.json())
                    .then(cities => {
                        citySelect.innerHTML = '<option selected disabled>Select Township</option>';

                        cities.forEach(town => {
                            citySelect.innerHTML += `<option value="${town.id}">${town.city_name}</option>`;
                        });

                        @if(old('city_id'))
                            townshipSelect.value = "{{ old('city_id') }}";
                        @endif
                                                                                                                                            });
            });

            // Auto-load dependent fields after validation fail
            @if(old('regions_state_id'))
                regionSelect.dispatchEvent(new Event('change'));
            @endif
                                                                                                                                });
    </script>

@endsection