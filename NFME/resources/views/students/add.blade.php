@extends('layouts.app')
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp
<style>
    .input-icon {
        position: absolute;
        right: 10px;
        top: 50%;
        transform: translateY(-50%);
        padding: 0px;
        margin: 0px;
        pointer-events: none;
    }
</style>
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-4">
                    <div class="col">
                        <div class="d-flex flex-wrap justify-content-between align-items-center">
                            <div>
                                <p class="display-6 fw-bold" style="font-size:20px">@lang('localizationkeys.AddStudentList')
                                </p>
                            </div>
                            <div class="d-flex gap-2 me-3">
                                <button type="button" class="px-3 btn btn-outline-primary btn-sm normal-btn"
                                    onclick="document.getElementById('studentForm').submit();">
                                    @lang('localizationkeys.Save')
                                </button>
                                <a href="{{ route('student.list') }}">
                                    <button type="button" class="px-3 btn btn-outline-danger btn-sm normal-btn">
                                        @lang('localizationkeys.Cancel01')
                                    </button>
                                </a>
                            </div>
                        </div>
                        @include('session-messages')
                        <div class="mb-4">
                            <form class="row g-3" action="{{ route('student.store') }}" method="POST"
                                enctype="multipart/form-data" id="studentForm">
                                @csrf
                                <div class="row g-3 ps-4" style="font-size:12px">
                                    {{-- Student Information --}}
                                    <div class="row g-3 col-12 col-lg-6 bg-white-10 pb-3" style="border-radius:10px;">
                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.StudentInformation')
                                            </p>
                                        </div>

                                        {{-- Photo --}}
                                        <div class="col-12 col-lg-6 ">
                                            <div class="d-flex flex-column rounded-3 justify-content-center align-items-center mb-3"
                                                style="border:1px dashed #ccc;">
                                                @if ($isEnableServer)
                                                    <img id="previewImage" src="{{ asset('public/preview.svg')}}" alt="Preview"
                                                        style="max-width:100%; height:165px; padding:5px;">
                                                @else
                                                    <img id="previewImage" src="/preview.svg" alt="Preview"
                                                        style="max-width:100%; height:165px; padding:5px;">
                                                @endif
                                                <input class="form-control visually-hidden" type="file" id="formFile"
                                                    name="photo" accept="image/*">
                                                <label for="formFile"
                                                    class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                    style="cursor:pointer; width:fit-content;">
                                                    @lang('localizationkeys.EnterStudentProfile')
                                                </label>
                                            </div>

                                            {{-- Class --}}
                                            <div class="row mt-2 mx-1">
                                                <select class="form-select" id="inputAssignToClass" name="level" required
                                                    style="font-size:12px; line-height:2.0;"
                                                    aria-placeholder="Select Level">
                                                    <option value="" disabled selected>
                                                        @lang('localizationkeys.SelectLevel')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup>
                                                    </option>
                                                    <option value="Level-1" {{ old('level') == 'Level-1' ? 'selected' : '' }}>
                                                        Level-1
                                                    </option>
                                                    <option value="Level-2" {{ old('level') == 'Level-2' ? 'selected' : '' }}>
                                                        Level-2
                                                    </option>
                                                    <option value="Level-3" {{ old('level') == 'Level-3' ? 'selected' : '' }}>
                                                        Level-3
                                                    </option>
                                                </select>
                                                @error('level')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                        </div>

                                        {{-- Right Column --}}
                                        <div class="col">
                                            {{-- Name --}}
                                            <div class="col pt-1">
                                                <label
                                                    class="form-label w-100 fw-bold">@lang('localizationkeys.StudentName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="student_name" placeholder=@lang('localizationkeys.Enter') required
                                                    value="{{ old('student_name') }}">
                                                @error('student_name')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            <div class="col pt-2">
                                                <label
                                                    class="form-label w-100 fw-bold">@lang('localizationkeys.NRCNumber')</label>
                                                <input type="text" class="my-form-control" style="font-size:12px" name="nrc"
                                                    placeholder=@lang('localizationkeys.Enter') required
                                                    value="{{ old('nrc') }}">
                                                @error('nrc')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>

                                            {{-- Birthday --}}
                                            <div class="col pt-2">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <label
                                                            class="form-label fw-bold">@lang('localizationkeys.DateOfBirth')<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                                        <div class="position-relative">
                                                            <input type="text" style="font-size:12px"
                                                                class="my-form-control" id="dob" name="dob"
                                                                autocomplete="off" placeholder="dd/mm/yyyy"
                                                                value="{{ old('dob') }}" required>
                                                            <img src="/public/Calendar.svg" alt="Calendar img" class="input-icon">
                                                        </div>
                                                    </div>
                                                    <div class="col-6">
                                                        <label
                                                            class="form-label fw-bold">@lang('localizationkeys.Age')</label>
                                                        <input type="text" class="my-form-control" id="age"
                                                            style="font-size:12px" disabled>
                                                    </div>
                                                </div>
                                            </div>

                                            {{-- Gender --}}
                                            <div class="col pt-2 ms-2">
                                                <label class="form-label fw-bold d-block">
                                                    @lang('localizationkeys.Gender')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>
                                                <div class="d-flex flex-wrap gap-3" style="font-size:12px;">
                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="gender"
                                                            id="gender_male" value="ကျား" {{ old('gender') == 'ကျား' ? 'checked' : '' }} required>
                                                        <label class="form-check-label" for="gender_male">
                                                            @lang('localizationkeys.Men')
                                                        </label>
                                                    </div>
                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="gender"
                                                            id="gender_female" value="မ" {{ old('gender') == 'မ' ? 'checked' : '' }}>
                                                        <label class="form-check-label" for="gender_female">
                                                            @lang('localizationkeys.Women')
                                                        </label>
                                                    </div>
                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="gender"
                                                            id="gender_novice" value="ကိုရင်" {{ old('gender') == 'ကိုရင်' ? 'checked' : '' }}>
                                                        <label class="form-check-label" for="gender_novice">
                                                            @lang('localizationkeys.Novice')
                                                        </label>
                                                    </div>

                                                    <div class="form-check">
                                                        <input class="form-check-input" type="radio" name="gender"
                                                            id="gender_nun" value="သီလရှင်" {{ old('gender') == 'သီလရှင်' ? 'checked' : '' }}>
                                                        <label class="form-check-label" for="gender_nun">
                                                            @lang('localizationkeys.Nun')
                                                        </label>
                                                    </div>
                                                </div>
                                                @error('gender')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            {{-- Attach file --}}
                                            {{-- Student Info Attach Files --}}
                                        </div>
                                        <div class="col-12">
                                            <label
                                                class="form-label fw-bold">@lang('localizationkeys.AttachDocuments')</label>
                                            <div class="border rounded p-2" style="background:#fafafa; font-size:12px;">
                                                <!-- Hidden file input -->
                                                <input type="file" id="fileUpload" multiple name="studentinfoAttachfile[]"
                                                    style="display:none;" accept=".pdf,.jpg,.jpeg,.png,.doc,.docx">
                                                <button type="button" id="uploadBtn"
                                                    class="btn btn-sm btn-outline-primary py-0 px-2">
                                                    + Add File
                                                </button>
                                                <small class="text-muted ms-2">Max 10 files</small>
                                                <!-- File preview list -->
                                                <div id="filePreviewList" class="d-flex flex-column gap-1 mt-2"></div>
                                            </div>
                                        </div>
                                    </div>
                                    {{-- Organization Section --}}
                                    <div class="col bg-white-10 p-3 ms-0 ms-lg-3" style="border-radius:10px;">
                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#F79009;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.OrganizationSection')
                                            </p>
                                        </div>

                                        <div class="row pt-2">
                                            {{-- Department / Organization --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.DepartmentAndOrganization')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select class="form-select" id="organizationSelect"
                                                    name="school_organization" data-old="{{ old('school_organization') }}"
                                                    style="font-size:12px" required>
                                                    <option value="" disabled selected>@lang('localizationkeys.Select')
                                                    </option>
                                                    @foreach($organizations as $org)
                                                        <option value="{{ $org }}" {{ old('school_organization') == $org ? 'selected' : '' }}>
                                                            {{ $org }}
                                                        </option>
                                                    @endforeach
                                                </select>
                                                @error('school_organization')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Region / State --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.RegionStates')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select class="form-select" id="stateSelect" name="regions_state_id"
                                                    data-old="{{ old('regions_state_id') }}" style="font-size:12px"
                                                    required>
                                                    <option value="" disabled selected>@lang('localizationkeys.Select')
                                                    </option>
                                                    @foreach($regions as $region)
                                                        <option value="{{ $region->id }}" {{ old('regions_state_id') == $region->id ? 'selected' : '' }}>
                                                            {{ $region->region_state_name }}
                                                        </option>
                                                    @endforeach
                                                </select>

                                                @error('regions_state_id')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- District --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Distinct')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select class="form-select" id="distinctSelect" name="distinct_id"
                                                    data-old="{{ old('distinct_id') }}" style="font-size:12px" required>
                                                    <option value="" disabled selected>@lang('localizationkeys.Select')
                                                    </option>
                                                    @foreach($distincts as $distinct)
                                                        <option value="{{ $distinct->id }}" {{ old('distinct_id') == $distinct->id ? 'selected' : '' }}>
                                                            {{ $distinct->distinct_name }}
                                                        </option>
                                                    @endforeach
                                                </select>

                                                @error('distinct_id')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Township --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Township')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select class="form-select" id="townshipSelect" name="township_id"
                                                    data-old="{{ old('township_id') }}" style="font-size:12px" required>
                                                    <option value="" disabled selected>@lang('localizationkeys.Select')
                                                    </option>
                                                    @foreach($townships as $township)
                                                        <option value="{{ $township->id }}" {{ old('township_id') == $township->id ? 'selected' : '' }}>
                                                            {{ $township->township_name }}
                                                        </option>
                                                    @endforeach
                                                </select>

                                                @error('township_id')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Camp --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.CampName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select class="form-select" id="campSelect" name="school_info_id"
                                                    data-old="{{ old('school_info_id') }}" style="font-size:12px" required>
                                                    <option value="" disabled selected>@lang('localizationkeys.Select')
                                                    </option>
                                                    @foreach($schools as $school)
                                                        <option value="{{ $school->id }}" {{ old('school_info_id') == $school->id ? 'selected' : '' }}>
                                                            {{ $school->school_name }}
                                                        </option>
                                                    @endforeach
                                                </select>

                                                @error('school_info_id')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Address --}}
                                            <div class="col pt-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Address')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>
                                                <textarea class="my-form-control" id="campAddress" name="address"
                                                    style="font-size:12px; height:auto; max-height:40px;" readonly disabled
                                                    required>{{ old('address') }}</textarea>
                                                @error('address')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                {{-- parent infor --}}
                                <div class="row g-3 ps-4" style="font-size:12px">
                                    <div class="row g-3 col-12 col-lg-6 bg-white-10 pb-3" style="border-radius:10px;">
                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.ParentInfo')
                                            </p>
                                        </div>
                                        <div class="col-12 col-md-6 pt-1">
                                            <label
                                                class="form-label w-100 fw-bold">@lang('localizationkeys.GuardianOrFatherName')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="my-form-control" style="font-size:12px"
                                                name="father_name" placeholder="@lang('localizationkeys.Enter')" required
                                                value="{{ old('father_name') }}">
                                            @error('father_name')
                                                <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-12 col-md-6 pt-1">
                                            <label
                                                class="form-label w-100 fw-bold">@lang('localizationkeys.GuardianOrMotherName')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="my-form-control" style="font-size:12px"
                                                name="mother_name" placeholder="@lang('localizationkeys.Enter')" required
                                                value="{{ old('mother_name') }}">
                                            @error('mother_name')
                                                <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col ">
                                            <label class="form-label fw-bold">@lang('localizationkeys.Address')</label>
                                            <textarea class="my-form-control"
                                                style="font-size:12px; height: auto; max-height: 100px;"
                                                name="parent_address" required>{{ old('parent_address') }}</textarea>
                                            @error('parent_address')
                                                <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                    </div>

                                    {{-- Last Attended School Info --}}
                                    <div class="col bg-white-10 p-3 ms-0 ms-lg-3" style="border-radius:10px;">
                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#F79009;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.LastAttendedSchoolInfo')
                                            </p>
                                        </div>

                                        <div class="row pt-2">
                                            {{-- LastAttendedSchoolName --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolName')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="last_attended_school_name"
                                                    placeholder="@lang('localizationkeys.Enter')"
                                                    value="{{ old('last_attended_school_name') }}">
                                            </div>

                                            {{-- LastAttendedSchoolTownship --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolTownship')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="last_attended_school_township"
                                                    placeholder="@lang('localizationkeys.Enter')"
                                                    value="{{ old('last_attended_school_township') }}">
                                            </div>

                                            {{-- LastAttendedSchoolGrade --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolGrade')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="last_attended_school_grade"
                                                    placeholder="@lang('localizationkeys.Enter')"
                                                    value="{{ old('last_attended_school_grade') }}">
                                            </div>

                                            {{-- LastAttendedSchoolYear --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolYear')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="last_attended_school_year"
                                                    placeholder="@lang('localizationkeys.Enter')"
                                                    value="{{ old('last_attended_school_year') }}">
                                            </div>

                                            {{-- Remarks --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Remarks')
                                                </label>
                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                    name="remark" placeholder="@lang('localizationkeys.Enter')"
                                                    value="{{ old('remark') }}">
                                            </div>
                                        </div>

                                    </div>
                                </div>
                        </div>
                    </div>
                    </form>
                </div>
                @include('layouts.footer')
            </div>
        </div>
    </div>
    </div>
    </div>

    {{-- JavaScript --}}

    <script>
        // Initialize Flatpickr once
        flatpickr("#dob", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: "{{ old('dob') }}",
            maxDate: "today", // prevent future dates
            onChange: function (selectedDates, dateStr, instance) {
                if (selectedDates.length > 0) {
                    const dob = selectedDates[0];
                    const today = new Date();

                    let years = today.getFullYear() - dob.getFullYear();
                    let months = today.getMonth() - dob.getMonth();

                    if (months < 0) {
                        years--;
                        months += 12;
                    }

                    document.getElementById('age').value = `${years} @lang('localizationkeys.Year') ${months} @lang('localizationkeys.Month')`;
                } else {
                    document.getElementById('age').value = '';
                }
            }
        });
    </script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {

            const orgSelect = document.getElementById('organizationSelect');
            const stateSelect = document.getElementById('stateSelect');
            const distinctSelect = document.getElementById('distinctSelect');
            const townshipSelect = document.getElementById('townshipSelect');
            const campSelect = document.getElementById('campSelect');
            const campAddress = document.getElementById('campAddress');

            const userRole = '{{ auth()->user()->role }}';

            const resetSelect = (select, text = '@lang("localizationkeys.Select")') => {
                select.innerHTML = `<option selected disabled>${text}</option>`;
            };

            const populateSelect = (select, items, valueKey, textKey, oldValue = null) => {
                resetSelect(select);

                if (!items || items.length === 0) return;

                if (items.length === 1) {
                    // Only one item → auto select it
                    select.innerHTML = `<option value="${items[0][valueKey]}" selected>${items[0][textKey]}</option>`;
                } else {
                    items.forEach(item => {
                        select.innerHTML += `<option value="${item[valueKey]}" ${item[valueKey] == oldValue ? 'selected' : ''}>${item[textKey]}</option>`;
                    });
                }
            };

            // ===============================
            // Organization → State
            // ===============================
            orgSelect.addEventListener('change', function () {
                const org = this.value;
                resetSelect(stateSelect, 'Loading...');
                resetSelect(distinctSelect);
                resetSelect(townshipSelect);
                resetSelect(campSelect);
                campAddress.value = '';

                if (!org) return;

                fetch(`/states-by-organization-byrole?org=${org}&role=${userRole}`)
                    .then(res => res.json())
                    .then(states => {
                        populateSelect(stateSelect, states, 'id', 'region_state_name');

                        // If only one state, trigger change automatically
                        if (states.length === 1) stateSelect.dispatchEvent(new Event('change'));
                    });
            });

            // ===============================
            // State → District
            // ===============================
            stateSelect.addEventListener('change', function () {
                const stateId = this.value;
                resetSelect(distinctSelect, 'Loading...');
                resetSelect(townshipSelect);
                resetSelect(campSelect);
                campAddress.value = '';

                if (!stateId) return;

                fetch(`/distincts-by-state-byrole?state_id=${stateId}&role=${userRole}`)
                    .then(res => res.json())
                    .then(distincts => {
                        populateSelect(distinctSelect, distincts, 'id', 'distinct_name');

                        if (distincts.length === 1) distinctSelect.dispatchEvent(new Event('change'));
                    });
            });

            // ===============================
            // District → Township
            // ===============================
            distinctSelect.addEventListener('change', function () {
                const org = orgSelect.value;
                const distinctId = this.value;
                resetSelect(townshipSelect, 'Loading...');
                resetSelect(campSelect);
                campAddress.value = '';

                if (!org || !distinctId) return;

                fetch(`/townships-by-org-distinct-byrole?distinct_id=${distinctId}&role=${userRole}`)
                    .then(res => res.json())
                    .then(townships => {
                        populateSelect(townshipSelect, townships, 'id', 'township_name');

                        if (townships.length === 1) townshipSelect.dispatchEvent(new Event('change'));
                    });
            });

            // ===============================
            // Township → Camp
            // ===============================
            townshipSelect.addEventListener('change', function () {
                const org = orgSelect.value;
                const stateId = stateSelect.value;
                const townshipId = this.value;

                resetSelect(campSelect, 'Loading...');
                campAddress.value = '';

                if (!org || !stateId || !townshipId) return;

                fetch(`/schools-by-state-township-byrole?state_id=${stateId}&township_id=${townshipId}&org=${org}&role=${userRole}`)
                    .then(res => res.json())
                    .then(schools => {
                        populateSelect(campSelect, schools, 'id', 'school_name');

                        if (schools.length === 1) campSelect.dispatchEvent(new Event('change'));
                    })
                    .catch(err => {
                        console.error('Error fetching schools:', err);
                        resetSelect(campSelect, 'Error loading schools');
                    });
            });

            // ===============================
            // Camp → Address
            // ===============================
            campSelect.addEventListener('change', function () {
                const schoolId = this.value;
                if (!schoolId) return;

                fetch(`/address_by_school_info_id_byrole?school_info_id=${schoolId}&role=${userRole}`)
                    .then(res => res.json())
                    .then(address => {
                        campAddress.value = address[0] ?? '-';
                    })
                    .catch(err => {
                        console.error('Error fetching address:', err);
                        campAddress.value = '-';
                    });
            });

            // ===============================
            // Restore old values after validation
            // ===============================
            const restoreOld = async () => {
                const orgOld = orgSelect.dataset.old;
                const stateOld = stateSelect.dataset.old;
                const distinctOld = distinctSelect.dataset.old;
                const townshipOld = townshipSelect.dataset.old;
                const campOld = campSelect.dataset.old;

                if (!orgOld) return;

                orgSelect.value = orgOld;

                const states = await fetch(`/states-by-organization?org=${orgOld}&role=${userRole}`).then(res => res.json());
                populateSelect(stateSelect, states, 'id', 'region_state_name', stateOld);

                if (stateOld) {
                    const distincts = await fetch(`/distincts-by-state?state_id=${stateOld}&role=${userRole}`).then(res => res.json());
                    populateSelect(distinctSelect, distincts, 'id', 'distinct_name', distinctOld);

                    if (distinctOld) {
                        const townships = await fetch(`/townships-by-org-distinct?org=${orgOld}&distinct_id=${distinctOld}&role=${userRole}`).then(res => res.json());
                        populateSelect(townshipSelect, townships, 'id', 'township_name', townshipOld);

                        if (townshipOld) {
                            const schools = await fetch(`/schools-by-state-township?state_id=${stateOld}&township_id=${townshipOld}&org=${orgOld}&role=${userRole}`).then(res => res.json());
                            populateSelect(campSelect, schools, 'id', 'school_name', campOld);

                            if (campOld) {
                                const address = await fetch(`/address_by_school_info_id?school_info_id=${campOld}`).then(res => res.json());
                                campAddress.value = address[0] ?? '-';
                            }
                        }
                    }
                }
            };

            restoreOld();

            /* ===============================
               6. PHOTO PREVIEW (UNCHANGED)
            ================================*/
            const fileInput = document.getElementById('formFile');
            if (fileInput) {
                fileInput.addEventListener('change', function (event) {

                    const file = event.target.files[0];
                    if (!file) return;

                    const reader = new FileReader();
                    reader.onload = e => {
                        document.getElementById('previewImage').src = e.target.result;
                    };
                    reader.readAsDataURL(file);
                });
            }
        });
    </script>
    <script>
        let selectedFiles = [];
        const fileUpload = document.getElementById("fileUpload");
        const uploadBtn = document.getElementById("uploadBtn");
        const filePreviewList = document.getElementById("filePreviewList");
        // Open file picker
        uploadBtn.addEventListener("click", () => fileUpload.click());
        // Handle file selection
        fileUpload.addEventListener("change", function (e) {
            const files = Array.from(e.target.files);
            files.forEach(file => {
                if (selectedFiles.length >= 10) {
                    alert("Maximum 10 files allowed");
                    return;
                }
                // prevent duplicates
                if (!selectedFiles.some(f => f.name === file.name && f.size === file.size)) {
                    selectedFiles.push(file);
                }
            });
            renderFileList();
        });

        // Render file preview
        function renderFileList() {
            filePreviewList.innerHTML = "";
            selectedFiles.forEach((file, index) => {
                const row = document.createElement("div");
                row.className = "d-flex justify-content-between align-items-center border rounded px-2 py-1";
                row.style.fontSize = "12px";
                row.innerHTML = `
                                        <span>${file.name}</span>
                                        <button type="button" class="btn btn-sm btn-link text-danger p-0" onclick="removeFile(${index})">✕</button>
                                    `;
                filePreviewList.appendChild(row);
            });
            // Update the actual input.files for form submission
            const dataTransfer = new DataTransfer();
            selectedFiles.forEach(file => dataTransfer.items.add(file));
            fileUpload.files = dataTransfer.files;
        }
        // Remove file
        function removeFile(index) {
            selectedFiles.splice(index, 1);
            renderFileList();
        }
    </script>
@endsection