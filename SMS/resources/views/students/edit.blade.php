@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
    if ($isEnableServer) {
        $studentProfileImgPath = $imagePathPrefix . '/preview.svg';
    } else {
        $studentProfileImgPath = '/preview.svg';
    }   
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                {{-- <div class="row pt-2"> --}}
                    <div class="row pt-4">
                        <div class="d-flex flex-wrap  justify-content-between align-items-center">
                            <p class="ms-3 fw-bold" style="font-size:20px">@lang('localizationkeys.EditStudent')</p>
                            <div class="d-flex gap-2 me-3">
                                <button type="button" class="px-3 btn btn-outline-primary"
                                    onclick="document.getElementById('studentForm').submit();">
                                     @lang('localizationkeys.Update')
                                </button>
                                <a href="{{ url()->previous() }}">
                                    <button type="button" class=" px-3 btn btn-outline-danger">
                                     @lang('localizationkeys.Cancel')
                                    </button>
                                </a>
                            </div>
                        </div>
                        @include('session-messages')
                        <div class="my-2">
                            <form class="row mx-1 mt-3" action="{{ route('student.update') }}" method="POST"
                                enctype="multipart/form-data" id="studentForm">
                                @csrf
                                <input type="hidden" name="student_id" value="{{ $student->id }}">
                                {{-- left side --}}
                                <div class="col-lg-6">
                                    <div class="row g-3 bg-white-10 p-2" style=" border-radius: 10px;font-size: 12px">
                                        <div class="" style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.BasicInfo')
                                            </p>
                                        </div>
                                        <div class=" col-12 col-md-6 ">
                                            <div class="d-flex flex-column rounded-3 justify-content-center align-items-center mb-3"
                                                style="border: 1px dashed #ccc;">
                                                <!-- Image preview area -->
                                                @if (isset($student->photo))
                                                    <img id="previewImage"
                                                        src="{{ isset($student->photo) ? asset($student->photo) : asset($studentProfileImgPath) }}"
                                                        class="rounded-3 card-img-top mb-3" alt="Profile photo"
                                                        style="max-width: 100%; height: 165px; padding: 5px;">
                                                @else
                                                    <img src="{{ asset($studentProfileImgPath) }}"
                                                        class="rounded-3 card-img-top mb-3" alt="Default profile photo"
                                                        style="max-width: 100%; height: 150px;">
                                                @endif
                                                <input class="form-control visually-hidden" type="file" id="formFile"
                                                    name="photo" accept="image/*">
                                                <input type="hidden" name="profile_url" value="{{ $student->photo }}">
                                                <label for="formFile"
                                                    class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                    style="cursor: pointer; width: fit-content;">
                                                    @lang('localizationkeys.SelectProfile')
                                                </label>
                                            </div>
                                            <div class="row mt-2">
                                                {{-- Grade (Class) --}}
                                                <div class="">
                                                    <select class="form-select" name="class_section" required style="font-size:12px">
                                                    <option disabled>Grade - Section</option>
                                                    @php
                                                        $currentValue = old('class_section',$promotion_info ? $promotion_info->class_id . '|' . ($promotion_info->section_id ?? ''):null);
                                                    @endphp
                                                    @foreach ($school_classes as $class)
                                                        {{-- Class with sections --}}
                                                        @if ($class->sections->count())
                                                            <optgroup label="{{ $class->class_name }}">
                                                                @foreach ($class->sections as $section)
                                                                    @php $value = $class->id . '|' . $section->id; @endphp
                                                                    <option value="{{ $value }}"
                                                                        {{ $currentValue === $value ? 'selected' : '' }}>
                                                                        {{ $class->class_name }} - {{ $section->section_name }}
                                                                    </option>
                                                                @endforeach
                                                            </optgroup>
                                                        {{-- Class without sections --}}
                                                        @else
                                                            @php $value = $class->id . '|'; @endphp
                                                            <option value="{{ $value }}" class="fw-bold"
                                                                {{ $currentValue === $value ? 'selected' : '' }}>
                                                                {{ $class->class_name }}
                                                            </option>
                                                        @endif

                                                    @endforeach
                                                </select>


                                                    @error('class_id')
                                                        <div class="text-danger">{{ $message }}</div>
                                                    @enderror
                                                </div>
                                            </div>
                                        </div>
                                        <div class="flex-column col ">
                                            <div class="col pt-1">
                                                <label for="inputFirstName" class="form-label w-100">
                                                    <div class="d-flex justify-content-between fw-bold">
                                                        <p class="mb-0">Name In Myanmar<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <p class="mb-0">မြန်မာဘာသာဖြင့်</p>
                                                    </div>
                                                </label>
                                                <input type="text" class="form-control" style="font-size: 12px"
                                                    id="inputFirstName" name="first_name" placeholder="ကျောင်းသားအမည်"
                                                    required value="{{ $student->first_name }}">
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputLastName" class="form-label w-100">
                                                    <div class="d-flex justify-content-between fw-bold">
                                                        <p class="mb-0">Name In English<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <p class="mb-0">English</p>
                                                    </div>
                                                </label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputLastName" name="last_name" placeholder="Enter Student Name"
                                                    required value="{{ $student->last_name }}">
                                            </div>
                                          <div class="col pt-2">
                                            <label for="inputBirthday" class="form-label fw-bold">
                                                @lang('localizationkeys.DateOfBirth')<sup><i class="bi bi-asterisk text-danger"></i></sup>
                                            </label>
                                            <input type="text" class="form-control" id="inputBirthday" name="birthday" placeholder="Birthday" style="font-size: 12px" required
                                                value="{{ $student->birthday ? \Carbon\Carbon::parse($student->birthday)->format('d/m/Y') : '' }}">
                                            </div>

                                            <div class="col pt-2">
                                                <label class="form-label fw-bold">
                                                    @lang('localizationkeys.Gender')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>

                                                <select name="gender" class="form-select" style="font-size:12px" required>
                                                    <option value="male" {{ old('gender', $student->gender) == 'male' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Male')
                                                    </option>
                                                    <option value="female" {{ old('gender', $student->gender) == 'female' ? 'selected' : '' }}>
                                                        @lang('localizationkeys.Female')
                                                    </option>
                                                </select>
                                            </div>
                                        </div>
                                    </div>
                                    {{-- student info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.StudentInfo')
                                            </p>
                                        </div>
                                        <div class="col-12 col-md-4 py-2">
                                            <label for="inputBoardRegistrationNumber"
                                                class="form-label fw-bold">@lang('localizationkeys.RegistrationNumber')</label>
                                            <input type="text" class="form-control" id="inputBoardRegistrationNumber"
                                                style="font-size: 12px" name="board_reg_no" placeholder="Registration No."
                                                value="{{ $academic_info->board_reg_no }}">
                                        </div>
                                        <div class="col-12 col-md-4 py-2">
                                            <label for="inputIdCardNumber"
                                                class="form-label fw-bold">@lang('localizationkeys.StudentId')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="form-control" style="font-size: 12px"
                                                id="inputIdCardNumber" name="id_card_number" placeholder="e.g.(sg1-001)"
                                                required value="{{ $promotion_info->id_card_number }}">
                                        </div>
                                        <div class="col-12 col-md-4 py-2">
                                            <label for="inputAddress2"
                                                class="form-label fw-bold">@lang('localizationkeys.NRCNumber')</label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputAddress2" name="nrc" placeholder="NRC Number"
                                                value="{{ $student->nrc }}">
                                        </div>
                                        <div class="col-12 col-md-4">
                                            <label for="inputSchoolRegisteredYear"
                                                class="form-label fw-bold">@lang('localizationkeys.SchoolRegisteredYear')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputSchoolRegisteredYear" name="school_registered_year" required
                                                value="{{ $student->school_registered_year }}">
                                        </div>
                                        <div class="col-12 col-md-4">
                                            <label for="inputBloodType"
                                                class="form-label fw-bold">@lang('localizationkeys.Bloodtype')</label>
                                            <select id="inputBloodType" style="font-size: 12px" class="form-select"
                                                name="blood_type" required>
                                                <option value="">@lang('localizationkeys.SelectBloodType')</option>
                                                @php
                                                    $bloodTypes = [
                                                        'A+',
                                                        'A-',
                                                        'B+',
                                                        'B-',
                                                        'O+',
                                                        'O-',
                                                        'AB+',
                                                        'AB-',
                                                        'other',
                                                    ];
                                                    $selectedBloodType = old(
                                                        'blood_type',
                                                        $student->blood_type ?? '',
                                                    );
                                                @endphp
                                                @foreach ($bloodTypes as $type)
                                                    <option value="{{ $type }}" {{ $selectedBloodType == $type ? 'selected' : '' }}>
                                                        {{ $type }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('blood_type')
                                                <div class="text-danger">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-12 col-md-4">
                                            <label for="inputStudentHeight"
                                                class="form-label fw-bold">@lang('localizationkeys.Height')</label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputStudentHeight" name="student_height" required
                                                value="{{ $student->student_height }}" placeholder="Height">
                                        </div>
                                        <div class="col-12 col-md-4  pt-2">
                                            <label for="inputPhone"
                                                class="form-label fw-bold">@lang('localizationkeys.StudentPhone')</label>
                                            <input type="text" style="font-size: 12px" class="form-control" id="inputPhone"
                                                name="phone" placeholder="+959 01......" required
                                                value="{{ $student->phone }}">
                                        </div>
                                        <div class="col-12 col-md-4  pt-2">
                                            <label
                                                class="form-label d-block fw-bold">@lang('localizationkeys.StayHostel')</label>
                                            @php
                                                $isStayHostel = old(
                                                    'is_stay_hostel',
                                                    $student->is_stay_hostel ?? null,
                                                );
                                            @endphp
                                            <div class="form-check form-check-inline">
                                                <input class="form-check-input" style="font-size: 12px" type="radio"
                                                    name="is_stay_hostel" id="stayHostelYes" value="1" {{ $isStayHostel == '1' ? 'checked' : '' }}>
                                                <label class="form-check-label"
                                                    for="stayHostelYes">@lang('localizationkeys.YesRdo')</label>
                                            </div>
                                            <div class="form-check form-check-inline">
                                                <input class="form-check-input" type="radio" name="is_stay_hostel"
                                                    id="stayHostelNo" value="0" {{ $isStayHostel == '0' ? 'checked' : '' }}>
                                                <label class="form-check-label"
                                                    for="stayHostelNo">@lang('localizationkeys.NoRdo')</label>
                                            </div>
                                        </div>
                                        <div class="col-12 col-md-4  pt-2">
                                            <label
                                                class="form-label d-block fw-bold">@lang('localizationkeys.TakeFerry')</label>
                                            <div class="form-check form-check-inline">
                                                <input class="form-check-input" type="radio" name="is_take_ferry"
                                                    id="takeFerryYes" value="1" {{ $student->is_take_ferry == '1' ? 'checked' : '' }}>
                                                <label class="form-check-label"
                                                    for="takeFerryYes">@lang('localizationkeys.YesRdo')</label>
                                            </div>
                                            <div class="form-check form-check-inline">
                                                <input class="form-check-input" type="radio" name="is_take_ferry"
                                                    id="takeFerryNo" value="0" {{ $student->is_take_ferry == '0' ? 'checked' : '' }}>
                                                <label class="form-check-label"
                                                    for="takeFerryNo">@lang('localizationkeys.NoRdo')</label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                {{-- right side --}}
                                <div class="col-lg-6">
                                    <div class="row bg-white-10 g-3 p-2" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #F79009;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.LoginInfo')
                                            </p>
                                        </div>
                                        <div class="row mb-10 pt-2">
                                            <div class="col ">
                                                <label for="inputEmail4"
                                                    class="form-label fw-bold">@lang('localizationkeys.UserName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputEmail4" name="username" required
                                                    value="{{ $student->username }}">
                                            </div>
                                            <div class="col">
                                                <label for="inputPassword4"
                                                    class="form-label fw-bold">@lang('localizationkeys.Password')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="hidden" name="password" value="{{ $student->password }}">
                                                <input type="password" style="font-size: 12px" class="form-control"
                                                    id="inputPassword4" name="password2" disabled
                                                    placeholder="Leave blank to keep current password">
                                            </div>
                                        </div>
                                    </div>
                                    {{-- Address info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.AddressInfo')
                                            </p>
                                        </div>
                                        <div class="pt-2">
                                            <label for="inputAddress"
                                                class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputAddress" name="address" placeholder="634 Main St" required
                                                value="{{ $student->address }}">
                                        </div>

                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="region_states_id" id="regions_state_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectRegionStates')
                                                </option>
                                                @foreach ($regions as $region)
                                                    <option value="{{ $region->id }}" {{ $region->id == $student->division ? 'selected' : '' }}>
                                                        {{ $region->region_state_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('region_states_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="distinct_id" id="distinct_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectDistinct')
                                                </option>
                                                @foreach ($distincts as $dist)
                                                    <option value="{{ $dist->id }}" {{ $dist->id == $student->distinct_geo ? 'selected' : '' }}>
                                                        {{ $dist->distinct_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('distinct_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="township_id" id="township_id"
                                                class="form-select" required>
                                                <option value="" disabled>@lang('localizationkeys.SelectTownship')
                                                </option>
                                                @foreach ($townships as $town)
                                                    <option value="{{ $town->id }}" {{ $town->id == $student->township_id ? 'selected' : '' }}>
                                                        {{ $town->township_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('township_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col-md-6 py-2">
                                            <select style="font-size: 12px" name="city_id" id="city_id" class="form-select"
                                                required>
                                                <option value="" disabled>@lang('localizationkeys.SelectCity')</option>
                                                @foreach ($cities as $city)
                                                    <option value="{{ $city->id }}" {{ $city->id == $student->city_id ? 'selected' : '' }}>
                                                        {{ $city->city_name }}
                                                    </option>
                                                @endforeach
                                            </select>
                                            @error('city_id')
                                                <div class="invalid-feedback">{{ $message }}</div>
                                            @enderror
                                        </div>

                                    </div>
                                    {{--
                                </div> --}}
                                {{--
                        </div> --}}
                        {{-- parent info --}}
                        <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                            <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                    @lang('localizationkeys.ParentInfo')
                                </p>
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputFatherName"
                                    class="form-label fw-bold">@lang('localizationkeys.FatherName')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputFatherName"
                                    name="father_name" placeholder="Father Name" required
                                    value="{{ $parent_info->father_name }}">
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputFatherPhone"
                                    class="form-label fw-bold">@lang('localizationkeys.FatherPhone')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputFatherPhone"
                                    name="father_phone" placeholder="+959 701......" required
                                    value="{{ $parent_info->father_phone }}">
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputFatherNrc"
                                    class="form-label fw-bold">@lang('localizationkeys.FatherNRC')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputFatherNrc"
                                    name="nrc_father" placeholder="NRC Number" required
                                    value="{{ $parent_info->nrc_father }}">
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputMotherName"
                                    class="form-label fw-bold">@lang('localizationkeys.MotherName')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputMotherName"
                                    name="mother_name" placeholder="Mother Name" required
                                    value="{{ $parent_info->mother_name }}">
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputMotherPhone"
                                    class="form-label fw-bold">@lang('localizationkeys.MotherPhone')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputMotherPhone"
                                    name="mother_phone" placeholder="+959 01......" required
                                    value="{{ $parent_info->mother_phone }}">
                            </div>
                            <div class="col-md-4 py-2">
                                <label for="inputMotherNrc"
                                    class="form-label fw-bold">@lang('localizationkeys.MotherNRC')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputMotherNrc"
                                    name="nrc_mother" placeholder="NRC Number" required
                                    value="{{ $parent_info->nrc_mother }}">
                            </div>
                            <div class="col-md-6">
                                <label for="inputMotherOccupation"
                                    class="form-label fw-bold">@lang('localizationkeys.MotherOccupation')</label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputMotherOccupation"
                                    name="mother_occupation" placeholder="Mother's Occupation" required
                                    value="{{ $parent_info->mother_occupation }}">
                            </div>
                            <div class="col-md-6">
                                <label for="inputFatherOccupation"
                                    class="form-label fw-bold">@lang('localizationkeys.FatherOccupation')</label>
                                <input type="text" class="form-control" style="font-size: 12px" id="inputFatherOccupation"
                                    name="father_occupation" placeholder="Father's Occupation" required
                                    value="{{ $parent_info->father_occupation }}">
                            </div>
                            {{--
                        </div> --}}
                    </div>
                </div>
                </form>
            </div>
        </div>
        {{--
    </div> --}}
    @include('layouts.footer')
    </div>
    </div>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const regionSelect = document.getElementById('regions_state_id');
            const distinctSelect = document.getElementById('distinct_id');
            const townshipSelect = document.getElementById('township_id');
            const citySelect = document.getElementById('city_id');

            const initialRegion = "{{ $student->division ?? '' }}";
            const initialDistinct = "{{ $student->distinct_geo ?? '' }}";
            const initialTownship = "{{ $student->township_id ?? '' }}";
            const initialCity = "{{ $student->city_id ?? '' }}";

            // Load Distincts
            function loadDistincts(regionId, selectedId = null) {
                distinctSelect.innerHTML = '<option value="" disabled selected>Select Distinct</option>';
                townshipSelect.innerHTML = '<option value="" disabled selected>Select Township</option>';
                citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';

                if (!regionId) return;

                fetch(`/distincts-by-region/${regionId}`)
                    .then(res => res.json())
                    .then(data => {
                        data.forEach(dist => {
                            const selected = dist.id == selectedId ? 'selected' : '';
                            distinctSelect.innerHTML +=
                                `<option value="${dist.id}" ${selected}>${dist.distinct_name}</option>`;
                        });
                        if (selectedId) loadTownships(selectedId, initialTownship);
                    });
            }

            // Load Townships
            function loadTownships(distinctId, selectedId = null) {
                townshipSelect.innerHTML = '<option value="" disabled selected>Select Township</option>';
                citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';

                if (!distinctId) return;

                fetch(`/townships-by-distinct/${distinctId}`)
                    .then(res => res.json())
                    .then(data => {
                        data.forEach(town => {
                            const selected = town.id == selectedId ? 'selected' : '';
                            townshipSelect.innerHTML +=
                                `<option value="${town.id}" ${selected}>${town.township_name}</option>`;
                        });
                        if (selectedId) loadCities(selectedId, initialCity);
                    });
            }

            // Load Cities
            function loadCities(townshipId, selectedId = null) {
                citySelect.innerHTML = '<option value="" disabled selected>Select City</option>';
                if (!townshipId) return;

                fetch(`/cities-by-township/${townshipId}`)
                    .then(res => res.json())
                    .then(data => {
                        data.forEach(city => {
                            const selected = city.id == selectedId ? 'selected' : '';
                            citySelect.innerHTML +=
                                `<option value="${city.id}" ${selected}>${city.city_name}</option>`;
                        });
                    });
            }

            // Event listeners for cascading
            regionSelect.addEventListener('change', e => {
                const newRegion = e.target.value;
                loadDistincts(newRegion);
            });

            distinctSelect.addEventListener('change', e => {
                const newDistinct = e.target.value;
                loadTownships(newDistinct);
            });

            townshipSelect.addEventListener('change', e => {
                const newTownship = e.target.value;
                loadCities(newTownship);
            });

            // Initialize with existing data
            if (initialRegion) {
                regionSelect.value = initialRegion;
                loadDistincts(initialRegion, initialDistinct);
            }
        });
        flatpickr("#inputBirthday", {
                enableTime: false,
                dateFormat: "d/m/Y",
                defaultDate: "{{ old('birthday') }}",
                maxDate: "today"   // prevent future dates
            });
        // Photo preview functionality
        document.getElementById('formFile').addEventListener('change', function (event) {
            const file = event.target.files[0];
            const previewImage = document.getElementById('previewImage');

            if (file) {
                const reader = new FileReader();
                reader.onload = function (e) {
                    previewImage.src = e.target.result;
                    previewImage.style.display = 'block';
                };
                reader.readAsDataURL(file);
            } else {
                previewImage.src = '/preview.svg';
            }
        });
    </script>
    @include('components.photos.photo-input')
@endsection