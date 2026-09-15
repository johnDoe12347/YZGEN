@extends('layouts.app')
@php
    $isEnableServer = env('IS_ENABLE_SERVER', false);
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-11 col-sm-11 col-md-11 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-3">
                    <div class="col">
                        <div class="d-flex flex-wrap justify-content-between align-items-center">
                            <div>
                                <p class="display-6 fw-bold" style="font-size:16px">@lang('localizationkeys.EditStudentInfo')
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
                            <form class="row g-3" action="{{ route('student.update', $student->id) }}" method="POST"
                                enctype="multipart/form-data" id="studentForm">
                                @csrf
                                @method('PUT')
                                <div class="row g-3 ps-4" style="font-size:12px">
                                    {{-- Student Information --}}
                                    <div class="row g-3 col-12 col-lg-6 bg-white-10 pb-3" style="border-radius:10px;">

                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.StudentInformation')
                                            </p>
                                        </div>
                                        {{-- Photo --}}
                                        <div class="col-12 col-lg-6">
                                            <div class="d-flex flex-column rounded-3 justify-content-center align-items-center mb-3"
                                                style="border:1px dashed #ccc;">
                                                @if($isEnableServer)
                                                {{-- Server photo --}}
                                                <img id="previewImage" src="{{ asset('/storage/app/public/'. $student->photo ?? 'public/imgs/profile.png') }}" style="max-width:100%; height:165px; padding:5px;" alt="Profile photo">
                                                @else
                                                {{-- Local photo --}}
                                                <img id="previewImage" src="{{ $student->photo ? asset('storage/' . $student->photo) : '/public/preview.svg' }}" alt="Preview" style="max-width:100%; height:165px; padding:5px;">
                                                @endif
                                                
                                                <input class="form-control visually-hidden" type="file" id="formFile" name="photo" accept="image/*">
                                                <label for="formFile"
                                                    class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                    style="cursor:pointer; width:fit-content;">
                                                    @lang('localizationkeys.UploadStudentProfile')
                                                    {{-- Enter Student Photo --}}
                                                </label>
                                            </div>

                                            {{-- Class --}}
                                            <div class="row mt-2">
                                                <select class="form-select" id="inputAssignToClass" name="level" required
                                                    style="font-size:12px">
                                                    <option value="">@lang('localizationkeys.SelectLevel')</option>
                                                    <option value="Level-1"
                                                        {{ $student->level == 'Level-1' ? 'selected' : '' }}>Level-1
                                                    </option>
                                                    <option value="Level-2"
                                                        {{ $student->level == 'Level-2' ? 'selected' : '' }}>Level-2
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
                                                <label class="form-label w-100 fw-bold">@lang('localizationkeys.StudentName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="form-control" style="font-size:12px"
                                                    name="student_name" placeholder="@lang('localizationkeys.StudentName')" required
                                                    value="{{ $student->student_name }}">
                                                @error('student_name')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- NRC --}}
                                            <div class="col pt-2">
                                                <label class="form-label w-100 fw-bold">@lang('localizationkeys.NRCNumber')</label>
                                                <input type="text" class="form-control" style="font-size:12px"
                                                    name="nrc" placeholder="@lang('localizationkeys.Enter')" required
                                                    value="{{ $student->nrc }}">
                                                @error('nrc')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Birthday --}}
                                            <div class="col pt-2">
                                                <div class="row">
                                                   <div class="col-6">
                                                        <label class="form-label fw-bold">@lang('localizationkeys.DateOfBirth')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                        <input type="text" class="my-form-control" id="dob_edit"
                                                            style="font-size:12px" name="dob" required
                                                            placeholder="dd/mm/yyyy"
                                                            value="{{ old('dob', $student->dob->format('d/m/Y')) }}">
                                                    </div>

                                                    <div class="col-6">
                                                        <label class="form-label fw-bold">@lang('localizationkeys.Age')</label>
                                                        <input type="text" class="my-form-control" id="age_edit"
                                                            style="font-size:12px" disabled>
                                                    </div>
                                                </div>
                                            </div>

                                            
                                            {{-- Gender --}}
                                            <div class="col pt-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.Gender')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select class="form-select" style="font-size:12px" name="gender" required>
                                                    <option value="ကျား"
                                                        {{ $student->gender == 'ကျား' ? 'selected' : '' }}>
                                                        ကျား</option>
                                                    <option value="မ" {{ $student->gender == 'မ' ? 'selected' : '' }}>
                                                        မ
                                                    </option>
                                                    <option value="ကိုရင်"
                                                        {{ $student->gender == 'ကိုရင်' ? 'selected' : '' }}>ကိုရင်
                                                    </option>
                                                    <option value="သီလရှင်"
                                                        {{ $student->gender == 'သီလရှင်' ? 'selected' : '' }}>သီလရှင်
                                                    </option>
                                                </select>
                                                @error('gender')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                        </div>
                                        {{-- Student File attach --}}
                                        <div class="col-12 pt-2">
                                                    <label class="form-label fw-bold">@lang('localizationkeys.AttachDocuments')</label>
    
                                                    <div class="border rounded p-2" style="background:#fafafa; font-size:12px;">
    
                                                        {{-- Hidden file input for new files --}}
                                                        <input type="file" id="fileUpload" multiple name="studentinfoAttachfile[]" style="display:none;" accept=".pdf,.jpg,.jpeg,.png,.doc,.docx">
                                                        <button type="button" id="uploadBtn" class="btn btn-sm btn-outline-primary py-0 px-2">+ Add File</button>
                                                        <small class="text-muted ms-2">Max 10 files</small>
    
                                                        {{-- File preview list --}}
                                                        <div id="filePreviewList" class="d-flex flex-column gap-1 mt-2">
    
                                                            {{-- Show existing files --}}
                                                            @if($student->attachFiles && $student->attachFiles->count() > 0)
                                                                @foreach($student->attachFiles as $file)
                                                                    <div class="d-flex justify-content-between align-items-center border rounded px-2 py-1 existing-file" style="font-size:12px;">
                                                                        <div>
                                                                            <i class="fa-regular fa-file"></i>
                                                                            @if ($isEnableServer)
                                                                                <a href="{{ asset('storage/app/public/' . $file->file_path) }}" target="_blank">{{ $file->document_name }}</a>
                                                                            
                                                                            @else
                                                                                <a href="{{ asset('storage/' . $file->file_path) }}" target="_blank">{{ $file->document_name }}</a>
                                                                            @endif
    
                                                                        </div>
                                                                        <div class="d-flex align-items-center gap-1">
                                                                            <input type="checkbox" name="delete_attach_files[]" value="{{ $file->id }}" class="form-check-input me-1" id="deleteFile{{ $file->id }}">
                                                                            <label for="deleteFile{{ $file->id }}" class="text-danger mb-0" style="font-size:12px;">Delete</label>
                                                                            {{-- <span class="badge bg-secondary">{{ $file->file_size }}</span> --}}
                                                                        </div>
                                                                    </div>
                                                                @endforeach
                                                            @endif
    
                                                        </div>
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
                                            {{-- Department --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.DepartmentAndOrganization')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                </label>
                                                <select class="form-select" style="font-size:12px"
                                                    id="organizationSelect" name="school_organization">
                                                    <option value="" disabled>Select Organization</option>
                                                    @foreach ($organizations as $organization)
                                                        <option value="{{ $organization }}"
                                                            {{ old('school_organization', $student->schoolInfo->school_organization ?? '') == $organization ? 'selected' : '' }}>
                                                            {{ $organization }}
                                                        </option>
                                                    @endforeach
                                                </select>
                                                @error('school_organization')
                                                    <div class="text-danger">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- State --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.RegionStates')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select class="form-select" id="stateSelect" style="font-size:12px"
                                                    name="regions_state_id" required>
                                                    <option value="{{ $student->schoolInfo->regionState->id ?? '' }}"
                                                        selected>
                                                        {{ $student->schoolInfo->regionState->region_state_name ?? '' }}
                                                    </option>
                                                </select>
                                                @error('regions_state_id')
                                                    <div class="text-danger">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Distinct --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.Distinct')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select class="form-select" id="distinctSelect" style="font-size:12px"
                                                    name="distinct_id" required>
                                                    <option value="{{ $student->schoolInfo->distinct->id ?? '' }}"
                                                        selected>
                                                        {{ $student->schoolInfo->distinct->distinct_name ?? '' }}
                                                    </option>
                                                </select>
                                                @error('distinct_id')
                                                    <div class="text-danger">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Township --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.Township')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select class="form-select" id="townshipSelect" style="font-size:12px"
                                                    name="township_id" required>
                                                    <option value="{{ $student->schoolInfo->township->id ?? '' }}"
                                                        selected>
                                                        {{ $student->schoolInfo->township->township_name ?? '' }}
                                                    </option>
                                                </select>
                                                @error('township_id')
                                                    <div class="text-danger">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Camp --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.CampName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select class="form-select" id="campSelect" style="font-size:12px"
                                                    name="school_info_id" required>
                                                    <option value="{{ $student->schoolInfo->id ?? '' }}" selected>
                                                        {{ $student->schoolInfo->school_name ?? '' }}
                                                    </option>
                                                </select>
                                                @error('school_info_id')
                                                    <div class="text-danger">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            {{-- Address --}}
                                            <div class="col pt-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <textarea class="form-control" style="font-size:12px" id="campAddress" name="address" readonly required>{{ $student->schoolInfo->address_detail ?? '' }}</textarea>
                                                @error('address')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                        </div>
                                    </div>

                                    {{-- Parent Information --}}
                                    {{-- Father --}}
                                    <div class="row g-3 ps-4" style="font-size:12px">
                                        <div class="row g-3 col-12 col-lg-6 bg-white-10 pb-3" style="border-radius:10px;">
                                            <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                                <p style="color:#00A5BD;font-size:16px;font-weight:bold">
                                                    @lang('localizationkeys.ParentInfo')
                                                </p>
                                            </div>
                                            <div class="col-12 col-md-6 pt-1">
                                                <label class="form-label w-100 fw-bold">@lang('localizationkeys.GuardianOrFatherName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="form-control" style="font-size:12px"
                                                    name="father_name" placeholder="@lang('localizationkeys.Enter')" required
                                                    value="{{ old('father_name', $parentInfo->father_name ?? '') }}">
                                                @error('father_name')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>

                                            <div class="col-12 col-md-6 pt-1">
                                                <label class="form-label w-100 fw-bold">@lang('localizationkeys.GuardianOrMotherName')<sup><i class="bi bi-asterisk text-danger"></i></sup></label>
                                                    </label>
                                                <input type="text" class="form-control" style="font-size:12px"
                                                    name="mother_name" placeholder="@lang('localizationkeys.Enter')" required
                                                    value="{{ old('mother_name', $parentInfo->mother_name ?? '') }}">
                                                @error('mother_name')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>

                                            <div class="col pt-2">
                                                <label class="form-label fw-bold">@lang('localizationkeys.Address')</label>
                                                <textarea class="form-control" style="font-size:12px" name="parent_address" required>{{ old('parent_address', $parentInfo->parent_address ?? '') }}</textarea>
                                                @error('parent_address')
                                                    <div class="text-danger" style="font-size:12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                        </div>


                                    <div class="col bg-white-10 p-3 ms-0 ms-lg-3" style="border-radius:10px;">

                                        <div style="border-bottom:1px solid #e5e4e4; width:100%;">
                                            <p style="color:#F79009;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.OrganizationSection')
                                            </p>
                                        </div>

                                        <div class="row pt-2">

                                            {{-- LastAttendedSchoolName --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolName')
                                                </label>

                                            <input type="text" class="my-form-control" style="font-size:12px"
                                                name="last_attended_school_name" placeholder="@lang('localizationkeys.Enter')" 
                                                value="{{ old('last_attended_school_name', $student->last_attended_school_name ?? '') }}">
                                            </div>

                                            {{-- LastAttendedSchoolTownship --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolTownship')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                name="last_attended_school_township" placeholder="@lang('localizationkeys.Enter')" 
                                                value="{{ old('last_attended_school_township', $student->last_attended_school_township ?? '') }}">
                                            </div>

                                            {{-- LastAttendedSchoolGrade --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolGrade')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                name="last_attended_school_grade" placeholder="@lang('localizationkeys.Enter')" 
                                                value="{{ old('last_attended_school_grade', $student->last_attended_school_grade ?? '') }}">
                                            </div>

                                            {{-- LastAttendedSchoolYear --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.LastAttendedSchoolYear')
                                                </label>

                                                <input type="text" class="my-form-control" style="font-size:12px"
                                                name="last_attended_school_year" placeholder="@lang('localizationkeys.Enter')" 
                                                value="{{ old('last_attended_school_year', $student->last_attended_school_year ?? '') }}">
                                            </div>

                                            {{-- Remarks --}}
                                            <div class="col-md-6 py-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Remarks')
                                                </label>

                                               <input type="text" class="my-form-control" style="font-size:12px"
                                                name="remark" placeholder="@lang('localizationkeys.Enter')" required
                                                value="{{ old('remark', $student->remark ?? '') }}">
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
    
    <script>
        function calculateAgeFromDMY(dobStr, ageOutputId) {
            const ageField = document.getElementById(ageOutputId);

            if (!dobStr) {
                ageField.value = '';
                return;
            }

            // Convert dd/mm/yyyy to Date object
            const parts = dobStr.split('/');
            if (parts.length !== 3) {
                ageField.value = '';
                return;
            }
            const dob = new Date(parts[2], parts[1]-1, parts[0]); // year, month (0-based), day
            const today = new Date();

            let years = today.getFullYear() - dob.getFullYear();
            let months = today.getMonth() - dob.getMonth();

            if (months < 0) {
                years--;
                months += 12;
            }

            ageField.value = `${years} @lang('localizationkeys.Year') ${months} @lang('localizationkeys.Month')`;
        }

        // Initialize Flatpickr
        flatpickr("#dob_edit", {
            enableTime: false,
            dateFormat: "d/m/Y",
            defaultDate: "{{ old('dob', $student->dob->format('d/m/Y')) }}",
            maxDate: "today",
            onChange: function(selectedDates, dateStr) {
                calculateAgeFromDMY(dateStr, 'age_edit');
            }
        });

        // Calculate age on page load
        document.addEventListener("DOMContentLoaded", function () {
            const dobValue = document.getElementById('dob_edit').value;
            calculateAgeFromDMY(dobValue, 'age_edit');
        });
        </script>

    {{-- <script>
    document.addEventListener('DOMContentLoaded', async function () {

        const orgSelect = document.getElementById('organizationSelect');
        const stateSelect = document.getElementById('stateSelect');
        const distinctSelect = document.getElementById('distinctSelect');
        const townshipSelect = document.getElementById('townshipSelect');
        const campSelect = document.getElementById('campSelect');
        const campAddress = document.getElementById('campAddress');
        document.getElementById('formFile').addEventListener('change', function(event) {
        const file = event.target.files[0];
        const preview = document.getElementById('previewImage');
        if (file) {
                preview.src = URL.createObjectURL(file);
            }
        });

        const userRole = '{{ auth()->user()->role }}';
        const OLD = {
            org: "{{ old('school_organization', $student->schoolInfo->school_organization ?? '') }}",
            state: "{{ old('regions_state_id', $student->schoolInfo->regions_state_id ?? '') }}",
            distinct: "{{ old('distinct_id', $student->schoolInfo->distinct_id ?? '') }}",
            township: "{{ old('township_id', $student->schoolInfo->township_id ?? '') }}",
            school: "{{ old('school_info_id', $student->schoolInfo->id ?? '') }}"
        };
        const resetSelect = (select, text = '@lang("localizationkeys.Select")') => {
            select.innerHTML = `<option value="">${text}</option>`;
        };

        const populateSelect = (select, data, valueKey, textKey, selected = null) => {
            resetSelect(select);
            data.forEach(item => {
                const isSelected = selected && selected == item[valueKey] ? 'selected' : '';
                select.innerHTML += `<option value="${item[valueKey]}" ${isSelected}>${item[textKey]}</option>`;
            });
        };

        const fetchStates = async (org, selected = null) => {
            if (!org) return;
            const res = await fetch(`/states-by-organization-byrole?org=${org}&role=${userRole}`);
            const data = await res.json();
            populateSelect(stateSelect, data, 'id', 'region_state_name', selected);
        };

        const fetchDistincts = async (stateId, selected = null) => {
            if (!stateId) return;
            const res = await fetch(`/distincts-by-state-byrole?state_id=${stateId}&role=${userRole}`);
            const data = await res.json();
            populateSelect(distinctSelect, data, 'id', 'distinct_name', selected);
        };

        const fetchTownships = async (org, distinctId, selected = null) => {
            if (!org || !distinctId) return;
            const res = await fetch(`/townships-by-org-distinct-byrole?org=${org}&distinct_id=${distinctId}&role=${userRole}`);
            const data = await res.json();
            populateSelect(townshipSelect, data, 'id', 'township_name', selected);
        };

        const fetchSchools = async (org, stateId, townshipId, selected = null) => {
            if (!org || !stateId || !townshipId) return;
            const res = await fetch(`/schools-by-state-township-byrole?org=${org}&state_id=${stateId}&township_id=${townshipId}&role=${userRole}`);
            const data = await res.json();
            populateSelect(campSelect, data, 'id', 'school_name', selected);
        };

        const fetchAddress = async (schoolId) => {
            if (!schoolId) return;
            const res = await fetch(`/address_by_school_info_id_byrole?school_info_id=${schoolId}&role=${userRole}`);
            const data = await res.json();
            campAddress.value = data[0] ?? '-';
        };
        orgSelect.addEventListener('change', async function () {
            const org = this.value;

            resetSelect(stateSelect);
            resetSelect(distinctSelect);
            resetSelect(townshipSelect);
            resetSelect(campSelect);
            campAddress.value = '';

            await fetchStates(org);
        });

        stateSelect.addEventListener('change', async function () {
            const stateId = this.value;

            resetSelect(distinctSelect);
            resetSelect(townshipSelect);
            resetSelect(campSelect);
            campAddress.value = '';

            await fetchDistincts(stateId);
        });

        distinctSelect.addEventListener('change', async function () {
            const distinctId = this.value;

            resetSelect(townshipSelect);
            resetSelect(campSelect);
            campAddress.value = '';

            await fetchTownships(orgSelect.value, distinctId);
        });

        townshipSelect.addEventListener('change', async function () {
            const townshipId = this.value;

            resetSelect(campSelect);
            campAddress.value = '';

            await fetchSchools(orgSelect.value, stateSelect.value, townshipId);
        });

        campSelect.addEventListener('change', async function () {
            await fetchAddress(this.value);
        });

        if (OLD.org) {
            orgSelect.value = OLD.org;

            await fetchStates(OLD.org, OLD.state);
            await fetchDistincts(OLD.state, OLD.distinct);
            await fetchTownships(OLD.org, OLD.distinct, OLD.township);
            await fetchSchools(OLD.org, OLD.state, OLD.township, OLD.school);
            await fetchAddress(OLD.school);
        }

    });
</script> --}}
<script>
        let selectedFiles = [];
        const fileUpload = document.getElementById("fileUpload");
        const uploadBtn = document.getElementById("uploadBtn");
        const filePreviewList = document.getElementById("filePreviewList");

        uploadBtn.addEventListener("click", () => fileUpload.click());

        fileUpload.addEventListener("change", function(e){
            const files = Array.from(e.target.files);

            files.forEach(file => {
                // max 10 total files
                const existingCount = document.querySelectorAll('.existing-file input[type=checkbox]').length;
                if(selectedFiles.length + existingCount >= 10){
                    alert("Maximum 10 files allowed (existing + new).");
                    return;
                }
                if(!selectedFiles.some(f => f.name === file.name && f.size === file.size)){
                    selectedFiles.push(file);
                }
            });

            renderFileList();
        });

        function renderFileList(){
            // Remove only new file previews
            document.querySelectorAll('.new-file').forEach(el => el.remove());

            selectedFiles.forEach((file, index) => {
                const row = document.createElement("div");
                row.className = "d-flex justify-content-between align-items-center border rounded px-2 py-1 new-file";
                row.style.fontSize = "12px";
                row.innerHTML = `
                    <span>${file.name}</span>
                    <button type="button" class="btn btn-sm btn-link text-danger p-0" onclick="removeFile(${index})">✕</button>
                `;
                filePreviewList.appendChild(row);
            });

            // Update input.files
            const dataTransfer = new DataTransfer();
            selectedFiles.forEach(file => dataTransfer.items.add(file));
            fileUpload.files = dataTransfer.files;
        }

        function removeFile(index){
            selectedFiles.splice(index, 1);
            renderFileList();
        }
        </script>
        <script>
        document.addEventListener('DOMContentLoaded', function () {
            const orgSelect = document.getElementById('organizationSelect');
            const stateSelect = document.getElementById('stateSelect');
            const distinctSelect = document.getElementById('distinctSelect');
            const townshipSelect = document.getElementById('townshipSelect');
            const campSelect = document.getElementById('campSelect');
            const campAddress = document.getElementById('campAddress');

            const userRole = '{{ auth()->user()->role }}'; // role
            console.log('User Role:', userRole);

            const resetSelect = (select, text = '@lang("localizationkeys.Select")') => {
                select.innerHTML = `<option selected disabled>${text}</option>`;
            };

            /* ===============================
               1. Organization → State
            ================================*/
            orgSelect.addEventListener('change', function () {
                const org = this.value;
                resetSelect(stateSelect, 'Loading...');
                resetSelect(distinctSelect);
                resetSelect(townshipSelect);
                resetSelect(campSelect);
                campAddress.value = '';

                if (!org) return;

                // Append role param to filter restricted roles
                fetch(`/states-by-organization-byrole?org=${org}&role=${userRole}`)
                    .then(res => res.json())
                    .then(states => {
                        console.log('States Response:', states); // Debug log
                        resetSelect(stateSelect);
                        states.forEach(s => {
                            stateSelect.innerHTML +=
                                `<option value="${s.id}">${s.region_state_name}</option>`;
                        });
                    });
            });

            /* ===============================
               2. State → District
            ================================*/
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
                        resetSelect(distinctSelect);
                        distincts.forEach(d => {
                            distinctSelect.innerHTML +=
                                `<option value="${d.id}">${d.distinct_name}</option>`;
                        });
                    });
            });

            /* ===============================
               3. District + Org → Township
            ================================*/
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
                        resetSelect(townshipSelect);
                        townships.forEach(t => {
                            townshipSelect.innerHTML +=
                                `<option value="${t.id}">${t.township_name}</option>`;
                        });
                    });
            });

            /* ===============================
            4. Township → Camp
            ===============================*/
            townshipSelect.addEventListener('change', function () {
                const org = orgSelect.value;
                const stateId = stateSelect.value;
                const townshipId = this.value;

                resetSelect(campSelect, 'Loading...');
                campAddress.value = '';

                if (!org || !stateId || !townshipId) return;

                // Correct fetch URL with all required params
                fetch(`/schools-by-state-township-byrole?state_id=${stateId}&township_id=${townshipId}&org=${org}&role=${userRole}`)
                    .then(res => res.json())
                    .then(schools => {
                        resetSelect(campSelect);
                        schools.forEach(s => {
                            campSelect.innerHTML +=
                                `<option value="${s.id}">${s.school_name}</option>`;
                        });
                    })
                    .catch(err => {
                        console.error('Error fetching schools:', err);
                        resetSelect(campSelect, 'Error loading schools');
                    });
            });

            /* ===============================
            5. Camp → Address
            ===============================*/
            campSelect.addEventListener('change', function () {
                const schoolId = this.value;
                const userRole = '{{ auth()->user()->role }}';

                console.log('Selected School ID:', schoolId);
                console.log('User Role:', userRole);

                if (!schoolId) return;

                fetch(`/address_by_school_info_id_byrole?school_info_id=${schoolId}&role=${userRole}`)
                    .then(res => res.json())
                    .then(address => {
                        if (address.error) {
                            console.error('Error fetching address:', address.error);
                            campAddress.value = '-';
                        } else {
                            campAddress.value = address[0] ?? '-';
                        }
                    })
                    .catch(err => {
                        console.error('Error fetching address:', err);
                        campAddress.value = '-';
                    });
            });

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

            /* ===============================
               7. RESTORE DATA AFTER VALIDATION
            ================================*/
            const orgOld = orgSelect.dataset.old;
            const stateOld = stateSelect.dataset.old;
            const distinctOld = distinctSelect.dataset.old;
            const townshipOld = townshipSelect.dataset.old;
            const campOld = campSelect.dataset.old;

            if (orgOld) {
                orgSelect.value = orgOld;
                fetch(`/states-by-organization?org=${orgOld}&role=${userRole}`)
                    .then(res => res.json())
                    .then(states => {
                        resetSelect(stateSelect);
                        states.forEach(s => {
                            stateSelect.innerHTML += `<option value="${s.id}" ${s.id == stateOld ? 'selected' : ''}>${s.region_state_name}</option>`;
                        });

                        if (!stateOld) return;

                        fetch(`/distincts-by-state?state_id=${stateOld}&role=${userRole}`)
                            .then(res => res.json())
                            .then(distincts => {
                                resetSelect(distinctSelect);
                                distincts.forEach(d => {
                                    distinctSelect.innerHTML += `<option value="${d.id}" ${d.id == distinctOld ? 'selected' : ''}>${d.distinct_name}</option>`;
                                });

                                if (!distinctOld) return;

                                fetch(`/townships-by-org-distinct?org=${orgOld}&distinct_id=${distinctOld}&role=${userRole}`)
                                    .then(res => res.json())
                                    .then(townships => {
                                        resetSelect(townshipSelect);
                                        townships.forEach(t => {
                                            townshipSelect.innerHTML += `<option value="${t.id}" ${t.id == townshipOld ? 'selected' : ''}>${t.township_name}</option>`;
                                        });

                                        if (!townshipOld) return;

                                        fetch(`/schools-by-state-township?state_id=${stateOld}&township_id=${townshipOld}&org=${orgOld}&role=${userRole}`)
                                            .then(res => res.json())
                                            .then(schools => {
                                                resetSelect(campSelect);
                                                schools.forEach(s => {
                                                    campSelect.innerHTML += `<option value="${s.id}" ${s.id == campOld ? 'selected' : ''}>${s.school_name}</option>`;
                                                });

                                                if (campOld) {
                                                    fetch(`/address_by_school_info_id?school_info_id=${campOld}`)
                                                        .then(res => res.json())
                                                        .then(address => {
                                                            campAddress.value = address[0] ?? '-';
                                                        });
                                                }
                                            });
                                    });
                            });
                    });
            }

        });
    </script>
        
@endsection
