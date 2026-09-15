@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row">
            <div class="col mt-3">
                <div class="d-flex flex-wrap justify-content-between align-items-center mb-2">
                    <div>
                        <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.EditCamp')</p>
                    </div>
                    <div class="d-flex gap-2 me-3">
                        <button type="button" class="px-3 btn btn-outline-primary btn-sm normal-btn"
                            onclick="document.getElementById('schoolForm').submit();">
                            @lang('localizationkeys.Save')
                        </button>

                        <a href="{{ route('school-infos.index') }}">
                            <button type="button" class="px-3 btn btn-outline-danger btn-sm normal-btn">
                            @lang('localizationkeys.Cancel01')
                            </button>
                        </a>
                    </div>
                    </div>
                    @include('session-messages')
                    <div class=" shadow-sm rounded-4 bg-white-10">
                    <div class="row px-4 py-3">
                        <form action="{{ route('school-infos.update', $school->id) }}" method="POST" id="schoolForm">
                            @csrf
                            @method('PUT')
                            <div class="row">
                                 {{-- School Organization --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.DepartmentAndOrganization')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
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
                                     {{-- Region / State --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.RegionStates')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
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
                            </div>

                            <div class="row">
                                {{-- Distinct --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Distinct')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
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
                            {{-- Township --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Township')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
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
                            </div>

                            {{-- School Name --}}
                            <div class="row">
                            
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.CampName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text"
                                       class="school-form-control text-14 @error('school_name') is-invalid @enderror"
                                       name="school_name"
                                       value="{{ old('school_name', $school->school_name) }}"
                                       placeholder="@lang('localizationkeys.Enter')" required>
                                @error('school_name')
                                <div class="invalid-feedback">{{ $message }}</div>
                                @enderror
                            </div>
                            {{-- Address --}}
                            <div class="col-12 col-lg-6 mb-3">
                                <label class="form-label fw-semibold text-14">@lang('localizationkeys.Address')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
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

    // -------- REGION CHANGE --------
    regionSelect.addEventListener('change', function () {

        const regionId = this.value;

        distinctSelect.innerHTML = '<option selected disabled>Loading...</option>';
        townshipSelect.innerHTML = '<option selected disabled>Select Township</option>';

        fetch(`/distincts-by-region?region_id=${regionId}`)
            .then(res => res.json())
            .then(distincts => {
                distinctSelect.innerHTML = '<option selected disabled>Select Distinct</option>';
                distincts.forEach(distinct => {
                    distinctSelect.innerHTML += `<option value="${distinct.id}">${distinct.distinct_name}</option>`;
                });
            })
            .catch(err => console.error(err));
    });

    // -------- DISTINCT CHANGE --------
    distinctSelect.addEventListener('change', function () {

        const distinctId = this.value;

        townshipSelect.innerHTML = '<option selected disabled>Loading...</option>';

        fetch(`/camp-townships-by-distinct?distinct_id=${distinctId}`)
            .then(res => res.json())
            .then(townships => {

                console.log('Townships:', townships);

                townshipSelect.innerHTML = '<option selected disabled>Select Township</option>';

                townships.forEach(town => {
                    townshipSelect.innerHTML += `<option value="${town.id}">${town.township_name}</option>`;
                });

            })
            .catch(err => console.error(err));
    });

});
</script>
@endsection
