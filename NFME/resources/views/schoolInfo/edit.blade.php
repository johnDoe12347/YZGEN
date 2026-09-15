@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')

            <div class="col mt-4">
                <div class="d-flex flex-wrap justify-content-between align-items-center mb-4">
                    <div>
                        <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.EditCamp')</p>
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
                    <div class=" shadow-sm rounded-4 bg-white-10">
                    <div class="row px-4 py-3">
                        <form action="{{ route('school-infos.update', $school->id) }}" method="POST" id="schoolForm">
                            @csrf
                            @method('PUT')

                            {{-- Region / State --}}
                            <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.RegionStates')<i class="bi bi-asterisk text-danger"></i></label>
                                <select name="regions_state_id" id="regions_state_id"
                                        class="form-select @error('regions_state_id') is-invalid @enderror text-14" required>
                                    @foreach($regions as $region)
                                        <option value="{{ $region->id }}"
                                            {{ old('regions_state_id', $school->regions_state_id) == $region->id ? 'selected' : '' }}>
                                            {{ $region->region_state_name }}
                                        </option>
                                    @endforeach
                                </select>
                                @error('regions_state_id')
                                <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            {{-- Distinct --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Distinct')<i class="bi bi-asterisk text-danger"></i></label>
                                <select class="form-select text-14" id="inputDistinct" name="distinct_id" required>
                                    {{-- Preload current --}}
                                    @if($school->distinct)
                                        <option value="{{ $school->distinct->id }}" selected>
                                            {{ $school->distinct->distinct_name }}
                                        </option>
                                    @endif
                                </select>
                                @error('distinct_id')
                                <div class="text-danger">{{ $message }}</div>
                                @enderror
                            </div>
                            </div>

                            {{-- Township --}}
                            <div class="row">
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Township')<i class="bi bi-asterisk text-danger"></i></label>
                                <select class="form-select text-14" id="inputTownship" name="township_id" required>
                                    {{-- Preload current --}}
                                    @if($school->township)
                                        <option value="{{ $school->township->id }}" selected>
                                            {{ $school->township->township_name }}
                                        </option>
                                    @endif
                                </select>
                                @error('township_id')
                                <div class="text-danger">{{ $message }}</div>
                                @enderror
                            </div>
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.DepartmentAndOrganization')<i class="bi bi-asterisk text-danger"></i></label>
                                <select name="school_organization" id="school_organization"
                                        class="form-select text-14 @error('school_organization') is-invalid @enderror" required>
                                    @php
                                        $orgValue = old('school_organization', $school->school_organization);
                                    @endphp

                                    <option value="ဦးစီးဌာန" {{ $orgValue == 'ဦးစီးဌာန' ? 'selected' : '' }}>ဦးစီးဌာန</option>
                                    <option value="တိုင်းဒေသကြီးအစိုးရ" {{ $orgValue == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>တိုင်းဒေသကြီးအစိုးရ</option>
                                    <option value="ကိုယ်ထူကိုယ်ထ" {{ $orgValue == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>ကိုယ်ထူကိုယ်ထ</option>
                                </select>
                                @error('school_organization')
                                <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                            
                            </div>

                            {{-- School Organization --}}
                            <div class="row">
                            
                            {{-- School Name --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.CampName')<i class="bi bi-asterisk text-danger"></i></label>
                                <input type="text"
                                       class="school-form-control text-14 @error('school_name') is-invalid @enderror"
                                       name="school_name"
                                       value="{{ old('school_name', $school->school_name) }}"
                                       placeholder="@lang('localizationkeys.Enter')" required>
                                @error('school_name')
                                <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>

                             <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Address')<i class="bi bi-asterisk text-danger"></i></label>
                                <textarea name="address_detail" rows="3"
                                          class="school-form-control text-14 @error('address_detail') is-invalid @enderror"
                                          required>{{ old('address_detail', $school->address_detail) }}</textarea>
                                @error('address_detail')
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


    {{-- Dependent Dropdown Script --}}
    <script>
document.addEventListener('DOMContentLoaded', function () {

    const regionSelect = document.getElementById('regions_state_id');
    const distinctSelect = document.getElementById('inputDistinct');
    const townshipSelect = document.getElementById('inputTownship');
    const citySelect = document.getElementById('inputCity');

    const oldRegion = "{{ old('regions_state_id', $school->regions_state_id) }}";
    const oldDistinct = "{{ old('distinct_id', $school->distinct_id) }}";
    const oldTownship = "{{ old('township_id', $school->township_id) }}";
    const oldCity = "{{ old('city_id', $school->city_id) }}";


    /** -------------------------
     * Load Distincts
     * ------------------------- */
    function loadDistincts(regionId, callback) {

        fetch(`/distincts-by-region?region_id=${regionId}`)
            .then(res => res.json())
            .then(data => {
                distinctSelect.innerHTML = '<option disabled>Select Distinct</option>';

                data.forEach(item => {
                    distinctSelect.innerHTML += `<option value="${item.id}">${item.distinct_name}</option>`;
                });

                distinctSelect.value = oldDistinct;
                if (callback) callback();
            });
    }


    /** -------------------------
     * Load Townships
     * ------------------------- */
    function loadTownships(distinctId, callback) {

        fetch(`/townships-by-distinct?distinct_id=${distinctId}`)
            .then(res => res.json())
            .then(data => {
                townshipSelect.innerHTML = '<option disabled>Select Township</option>';

                data.forEach(item => {
                    townshipSelect.innerHTML += `<option value="${item.id}">${item.township_name}</option>`;
                });

                townshipSelect.value = oldTownship;

                if (callback) callback();
            });
    }


    /** -------------------------
     * Load Cities
     * ------------------------- */
    function loadCities(townshipId) {

        fetch(`/cities-by-township?township_id=${townshipId}`)
            .then(res => res.json())
            .then(data => {
                citySelect.innerHTML = '<option disabled>Select City</option>';

                data.forEach(item => {
                    citySelect.innerHTML += `<option value="${item.id}">${item.city_name}</option>`;
                });

                citySelect.value = oldCity;
            });
    }


    /** -------------------------
     * AUTO LOAD ON PAGE LOAD
     * ------------------------- */
    loadDistincts(oldRegion, function () {
        loadTownships(oldDistinct, function () {
            loadCities(oldTownship);
        });
    });


    /** -------------------------
     * USER CHANGES REGION
     * ------------------------- */
    regionSelect.addEventListener('change', function () {
        loadDistincts(this.value);
        townshipSelect.innerHTML = '<option disabled>Select Distinct First</option>';
        citySelect.innerHTML = '<option disabled>Select Township First</option>';
    });


    /** -------------------------
     * USER CHANGES DISTINCT
     * ------------------------- */
    distinctSelect.addEventListener('change', function () {
        loadTownships(this.value);
        citySelect.innerHTML = '<option disabled>Select Township First</option>';
    });


    /** -------------------------
     * USER CHANGES TOWNSHIP
     * ------------------------- */
    townshipSelect.addEventListener('change', function () {
        loadCities(this.value);
    });

});
</script>


@endsection
