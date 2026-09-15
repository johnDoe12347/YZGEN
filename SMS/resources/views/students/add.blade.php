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
                <div class="row pt-4">
                    {{-- <div class="col "> --}}
                        <div class="d-flex flex-wrap  justify-content-between align-items-center">
                            <p class="ms-3 fw-bold" style="font-size:20px">@lang('localizationkeys.AddStudent')</p>
                            <div class="d-flex gap-2 me-3">
                                <button type="button" class="px-3 btn btn-outline-primary"
                                    onclick="document.getElementById('studentForm').submit();">
                                    @lang('localizationkeys.Save')
                                </button>
                                <a href="{{ url()->previous() }}">
                                    <button type="button" class=" px-3 btn btn-outline-danger">
                                     @lang('localizationkeys.Cancel')
                                    </button>
                                </a>
                            </div>
                        </div>
                        @include('session-messages')
                        <div class="">
                            <form class="row mx-1" action="{{ route('student.store') }}" method="POST"
                                enctype="multipart/form-data" id="studentForm">
                                @csrf
                            <div class="col-lg-6">
                                    {{-- <div class="row g-3 " style="font-size: 12px"> --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div class="" style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">@lang('localizationkeys.BasicInfo')</p>
                                        </div>
                                        <div class="col-12 col-md-6">
                                            <div class="d-flex flex-column rounded-3 justify-content-center align-items-center mb-3"
                                                style="border: 1px dashed #ccc;">
                                                <img id="previewImage" src="{{ asset($studentProfileImgPath) }}" alt="Preview"
                                                    style="max-width: 100%; height: 165px;  padding: 5px;">
                                                <input class="form-control visually-hidden" type="file" id="formFile"
                                                    name="photo" accept="image/*">
                                                <label for="formFile"
                                                    class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                    style="cursor: pointer; width: fit-content;">
                                                    @lang('localizationkeys.SelectProfile')
                                                </label>
                                            </div>

                                            <div class="row mt-2">
                                                <div class="">
                                                    <select class="form-select" name="class_section" required style="font-size:12px">
                                                    <option disabled selected>Grade - Section</option>
                                                    @foreach ($school_classes as $class)
                                                        {{-- Class with sections --}}
                                                        @if ($class->sections->count())
                                                            <optgroup label="{{ $class->class_name }}">
                                                                @foreach ($class->sections as $section)
                                                                    <option value="{{ $class->id }}|{{ $section->id }}">
                                                                        {{ $class->class_name }} - {{ $section->section_name }}
                                                                    </option>
                                                                @endforeach
                                                            </optgroup>
                                                        {{-- Class without sections --}}
                                                        @else
                                                            <option value="{{ $class->id }}|" class="fw-bold">
                                                                {{ $class->class_name }}
                                                            </option>
                                                        @endif
                                                    @endforeach
                                                </select>
                                                    @error('section_id')
                                                        <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                        </div>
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
                                                <input type="text"  class="my-form-control" style="font-size: 12px ;"
                                                    id="inputFirstName" name="first_name" placeholder="ကျောင်းသားအမည်"
                                                    required value="{{ old('first_name') }}">
                                                @error('first_name')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputLastName" class="form-label w-100">
                                                    <div class="d-flex justify-content-between fw-bold">
                                                        <p class="mb-0">Name In English<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></p>
                                                        <p class="mb-0">English</p>
                                                    </div>
                                                </label>
                                                <input type="text" style="font-size: 12px" class="my-form-control"
                                                    id="inputLastName" name="last_name" placeholder="Enter Student Name"
                                                    required value="{{ old('last_name') }}">
                                                @error('last_name')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                            <div class="col pt-2">
                                                <label for="inputBirthday" class="form-label fw-bold">
                                                    @lang('localizationkeys.DateOfBirth')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup>
                                                </label>
                                                <input type="text" class="my-form-control" id="inputBirthday" name="birthday"
                                                    placeholder="Birthday" style="font-size: 12px" autocomplete="off" required> 
                                                @error('birthday')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                                @enderror
                                            </div>

                                            <div class="col pt-2">
                                                <label for="inputState" class="form-label fw-bold">@lang('localizationkeys.Gender')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select id="inputState" style="font-size: 12px" class="form-select"
                                                    name="gender" required>
                                                    <option value="Male"
                                                        {{ old('gender') == 'male' ? 'selected' : '' }}>@lang('localizationkeys.Male')
                                                    </option>
                                                    <option value="Female"
                                                        {{ old('gender') == 'female' ? 'selected' : '' }}>@lang('localizationkeys.Female')
                                                    </option>
                                                </select>
                                                @error('gender')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                        </div>
                                    {{-- </div> --}}
                                </div>
                                {{-- student Information --}}
                                {{-- <div class="row g-3 mt-3" style="font-size: 12px"> --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                            <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                    @lang('localizationkeys.StudentInfo')</p>
                                            </div>
                                            <div class="col-12 col-md-4 py-2">
                                                <label for="inputBoardRegistrationNumber"
                                                    class="form-label fw-bold">@lang('localizationkeys.RegistrationNumber')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control"
                                                    id="inputBoardRegistrationNumber" style="font-size: 12px"
                                                    name="board_reg_no" placeholder="Registration No."
                                                    value="{{ old('board_reg_no') }}">
                                                @error('board_reg_no')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-4 py-2">
                                                <label for="inputIdCardNumber"
                                                    class="form-label fw-bold">@lang('localizationkeys.StudentId')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control"
                                                    style="font-size: 12px"id="inputIdCardNumber" name="id_card_number"
                                                    placeholder="e.g.(sg1-001)" required
                                                    value="{{ old('id_card_number') }}">
                                                @error('id_card_number')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-4 py-2">
                                                <label for="nrc"
                                                    class="form-label fw-bold">@lang('localizationkeys.NRCNumber')</label>
                                                <input type="text" style="font-size: 12px" class="my-form-control"
                                                    id="nrc" name="nrc" placeholder="NRC Number"
                                                    value="{{ old('nrc') }}">
                                            </div>
                                            <div class="col-12 col-md-4 ">
                                                <label for="inputSchoolRegisteredYear"
                                                    class="form-label fw-bold">@lang('localizationkeys.SchoolRegisteredYear')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" style="font-size: 12px" class="my-form-control"
                                                    id="inputSchoolRegisteredYear" name="school_registered_year"
                                                    placeholder="eg.2012,2020" required
                                                    value="{{ old('school_registered_year') }}">
                                                @error('school_registered_year')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-4 ">
                                                <label for="inputBloodType"
                                                    class="form-label fw-bold">@lang('localizationkeys.Bloodtype')</label>
                                                <select id="inputBloodType" style="font-size: 12px" class="form-select"
                                                    name="blood_type">
                                                    <option value=""> @lang('localizationkeys.SelectBloodType')</option>
                                                    <option {{ old('blood_type') == 'A+' ? 'selected' : '' }}>A+</option>
                                                    <option {{ old('blood_type') == 'A-' ? 'selected' : '' }}>A-</option>
                                                    <option {{ old('blood_type') == 'B+' ? 'selected' : '' }}>B+</option>
                                                    <option {{ old('blood_type') == 'B-' ? 'selected' : '' }}>B-</option>
                                                    <option {{ old('blood_type') == 'O+' ? 'selected' : '' }}>O+</option>
                                                    <option {{ old('blood_type') == 'O-' ? 'selected' : '' }}>O-</option>
                                                    <option {{ old('blood_type') == 'AB+' ? 'selected' : '' }}>AB+</option>
                                                    <option {{ old('blood_type') == 'AB-' ? 'selected' : '' }}>AB-</option>
                                                    <option {{ old('blood_type') == 'other' ? 'selected' : '' }}>Other
                                                    </option>
                                                </select>
                                            </div>
                                            <div class="col-12 col-md-4 ">
                                                <label for="inputStudentHeight"
                                                    class="form-label fw-bold">@lang('localizationkeys.Height')</label>
                                                <input type="text" style="font-size: 12px" class="my-form-control"
                                                    id="inputStudentHeight" name="student_height"
                                                    value="{{ old('student_height') }}" placeholder="Height">
                                            </div>
                                            <div class="col-12 col-md-4  pt-2">
                                                <label for="inputPhone"
                                                    class="form-label fw-bold">@lang('localizationkeys.StudentPhone')</label>
                                                <input type="text" style="font-size: 12px" class="my-form-control"
                                                    id="inputPhone" name="phone" placeholder="+959 01......"
                                                    value="{{ old('phone') }}">
                                            </div>
                                            <div class="col-12 col-md-4  pt-2">
                                                <label class="form-label d-block fw-bold">@lang('localizationkeys.StayHostel')</label>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input" style="font-size: 12px"
                                                        type="radio" name="is_stay_hostel" id="stayHostelYes"
                                                        value="1"
                                                        {{ old('is_stay_hostel') == '1' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="stayHostelYes">@lang('localizationkeys.YesRdo')</label>
                                                </div>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input" type="radio" name="is_stay_hostel"
                                                        id="stayHostelNo" value="0"
                                                        {{ old('is_stay_hostel', '0') == '0' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="stayHostelNo">@lang('localizationkeys.NoRdo')</label>
                                                </div>
                                                @error('is_stay_hostel')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-4  pt-2">
                                                <label class="form-label d-block fw-bold">@lang('localizationkeys.TakeFerry')</label>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input"
                                                        @error('is_take_ferry') is-invalid @enderror type="radio"
                                                        name="is_take_ferry" id="takeFerryYes" value="1"
                                                        {{ old('is_take_ferry') == '1' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="takeFerryYes">@lang('localizationkeys.YesRdo')</label>
                                                </div>
                                                <div class="form-check form-check-inline">
                                                    <input class="form-check-input"
                                                        @error('is_take_ferry') is-invalid @enderror type="radio"
                                                        name="is_take_ferry" id="takeFerryNo" value="0"
                                                        {{ old('is_take_ferry', '0') == '0' ? 'checked' : '' }}>
                                                    <label class="form-check-label"
                                                        for="takeFerryNo">@lang('localizationkeys.NoRdo')</label>
                                                </div>
                                                @error('is_take_ferry')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                        </div>
                                    {{-- </div> --}}
                                {{-- </div> --}}
                            </div>
                            {{-- right side --}}
                            <div class="col-lg-6">
                                {{-- login info --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                            <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                <p style="color: #F79009;font-size:16px;font-weight:bold">
                                                    @lang('localizationkeys.LoginInfo')</p>
                                            </div>
                                            <div class="row mb-10 pt-2">
                                                <div class="col ms-3 ">
                                                    <label for="inputEmail4"
                                                        class="form-label fw-bold">@lang('localizationkeys.UserName')<sup><i
                                                                class="bi bi-asterisk text-danger"></i></sup></label>
                                                    <input type="text" style="font-size: 12px" class="my-form-control"
                                                        id="inputEmail4" name="username" required
                                                        value="{{ old('username') }}">
                                                    @error('username')
                                                        <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                        </div>
                                                    @enderror
                                                </div>
                                                <div class="col">
                                                    <label for="inputPassword4"
                                                        class="form-label fw-bold">
                                                        @lang('localizationkeys.Password')
                                                        <sup><i class="bi bi-asterisk text-danger"></i></sup>
                                                    </label>

                                                    <div class="position-relative">
                                                        <input type="password"
                                                            style="font-size: 12px; padding-right: 35px;"
                                                            class="my-form-control"
                                                            id="inputPassword4"
                                                            name="password"
                                                            placeholder="Password must be at least 8 characters"
                                                            required>

                                                        <!-- Eye Icon -->
                                                        <i class="bi bi-eye-slash position-absolute"
                                                            id="togglePassword"
                                                            style="top: 50%; right: 10px; transform: translateY(-50%); cursor: pointer;">
                                                        </i>
                                                    </div>
                                                    @error('password')
                                                        <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                        </div>
                                                    @enderror
                                                </div>
                                            </div>
                                     </div>
                                {{-- Address Information --}}
                                            <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                                    <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                        <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                            @lang('localizationkeys.AddressInfo')</p>
                                                    </div>
                                                    <div class="pt-2">
                                                        <label for="inputAddress"
                                                            class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i
                                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                                        <input type="text" style="font-size: 12px"
                                                            class="my-form-control" id="inputAddress" name="address"
                                                            placeholder="634 Main St" required
                                                            value="{{ old('address') }}">
                                                        @error('address')
                                                            <div class="text-danger" style="font-size: 12px;">
                                                                {{ $message }}</div>
                                                        @enderror
                                                    </div>

                                                    <div class="col-md-6 py-2">
                                                        <select class="form-select" id="region_states_id"
                                                            style="font-size: 12px" name="region_states_id" required>
                                                            <option value="" selected disabled>@lang('localizationkeys.SelectRegionStates')
                                                            </option>
                                                            @foreach ($regions as $region)
                                                                <option value="{{ $region->id }}">
                                                                    {{ $region->region_state_name }}</option>
                                                            @endforeach
                                                        </select>
                                                    </div>

                                                    <div class="col-md-6 py-2">
                                                        <select class="form-select" id="distinct_id"
                                                            style="font-size: 12px" name="distinct_id" required>
                                                            <option value="" selected disabled>@lang('localizationkeys.SelectDistinct')
                                                        </select>
                                                    </div>

                                                    <div class="col-md-6 py-2">
                                                        <select class="form-select" id="township_id"
                                                            style="font-size: 12px" name="township_id" required>
                                                            <option value="" selected disabled>@lang('localizationkeys.SelectTownship')
                                                        </select>
                                                    </div>
                                                    <div class="col-md-6 py-2">
                                                        <select class="form-select" id="city_id"
                                                            style="font-size: 12px" name="city_id">
                                                            <option value="" selected disabled>@lang('localizationkeys.SelectCity')
                                                        </select>
                                                    </div>
                                            </div>
                                            {{-- parent Information --}}
                                    <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                            <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                    @lang('localizationkeys.ParentInfo')</p>
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputFatherName"
                                                    class="form-label fw-bold">@lang('localizationkeys.FatherName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputFatherName" name="father_name" placeholder="Father Name"
                                                    required value="{{ old('father_name') }}">
                                                @error('father_name')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputFatherPhone"
                                                    class="form-label fw-bold">@lang('localizationkeys.FatherPhone')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputFatherPhone" name="father_phone"
                                                    placeholder="+959 701......" required
                                                    value="{{ old('father_phone') }}">
                                                @error('father_phone')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputFatherNrc"
                                                    class="form-label fw-bold">@lang('localizationkeys.FatherNRC')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputFatherNrc" name="nrc_father" placeholder="NRC Number"
                                                    required value="{{ old('nrc_father') }}">
                                                @error('nrc_father')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputMotherName"
                                                    class="form-label fw-bold">@lang('localizationkeys.MotherName')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputMotherName" name="mother_name" placeholder="Mother Name"
                                                    required value="{{ old('mother_name') }}">
                                                @error('mother_name')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputMotherPhone"
                                                    class="form-label fw-bold">@lang('localizationkeys.MotherPhone')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputMotherPhone" name="mother_phone" placeholder="+959 01......"
                                                    required value="{{ old('mother_phone') }}">
                                                @error('mother_phone')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-4 py-2">
                                                <label for="inputMotherNrc"
                                                    class="form-label fw-bold">@lang('localizationkeys.MotherNRC')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputMotherNrc" name="nrc_mother" placeholder="NRC Number"
                                                    required value="{{ old('nrc_mother') }}">
                                                @error('nrc_mother')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-6">
                                                <label for="inputMotherOccupation"
                                                    class="form-label fw-bold">@lang('localizationkeys.MotherOccupation')</label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputMotherOccupation" name="mother_occupation"
                                                    placeholder="Mother's Occupation" required
                                                    value="{{ old('mother_occupation') }}">
                                                @error('mother_occupation')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-md-6">
                                                <label for="inputFatherOccupation"
                                                    class="form-label fw-bold">@lang('localizationkeys.FatherOccupation')</label>
                                                <input type="text" class="my-form-control" style="font-size: 12px"
                                                    id="inputFatherOccupation" name="father_occupation"
                                                    placeholder="Father's Occupation" required
                                                    value="{{ old('father_occupation') }}">
                                                @error('father_occupation')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                             </div>
                                    </div>
                            </div>
                                <input type="hidden" name="session_id" value="{{ $current_school_session_id }}">
                            </form>
                        </div>
                        {{--
                    </div> --}}
                    @include('layouts.footer')
                </div>
            </div>
        </div>
        <script>
            const language = {
                selectRegion: "@lang('localizationkeys.SelectRegionStates')",
                selectDistinct: "@lang('localizationkeys.SelectDistinct')",
                selectTownship: "@lang('localizationkeys.SelectTownship')",
                selectCity: "@lang('localizationkeys.SelectCity')"
            };

            document.addEventListener('DOMContentLoaded', function () {

                const regionSelect = document.getElementById('region_states_id');
                const distinctSelect = document.getElementById('distinct_id');
                const townshipSelect = document.getElementById('township_id');
                const citySelect = document.getElementById('city_id');

                const oldRegion = "{{ old('region_states_id') }}";
                const oldDistinct = "{{ old('distinct_id') }}";
                const oldTownship = "{{ old('township_id') }}";
                const oldCity = "{{ old('city_id') }}";

                function resetSelect(select, text) {
                    select.innerHTML = `<option value="" disabled selected>${text}</option>`;
                }

                function loadDistincts(regionId, selected = null) {
                    if (!regionId) return;

                    fetch(`/distincts-by-region/${regionId}`)
                        .then(res => res.json())
                        .then(data => {
                            resetSelect(distinctSelect, language.selectDistinct);

                            data.forEach(item => {
                                distinctSelect.innerHTML +=
                                    `<option value="${item.id}" ${selected == item.id ? 'selected' : ''}>
                                ${item.distinct_name}
                            </option>`;
                            });

                            if (selected) loadTownships(selected, oldTownship);
                        });
                }

                function loadTownships(distinctId, selected = null) {
                    if (!distinctId) return;

                    fetch(`/townships-by-distinct/${distinctId}`)
                        .then(res => res.json())
                        .then(data => {
                            resetSelect(townshipSelect, language.selectTownship);

                            data.forEach(item => {
                                townshipSelect.innerHTML +=
                                    `<option value="${item.id}" ${selected == item.id ? 'selected' : ''}>
                                ${item.township_name}
                            </option>`;
                            });

                            if (selected) loadCities(selected, oldCity);
                        });
                }

                function loadCities(townshipId, selected = null) {
                    if (!townshipId) return;

                    fetch(`/cities-by-township/${townshipId}`)
                        .then(res => res.json())
                        .then(data => {
                            resetSelect(citySelect, language.selectCity);

                            data.forEach(item => {
                                citySelect.innerHTML +=
                                    `<option value="${item.id}" ${selected == item.id ? 'selected' : ''}>
                                ${item.city_name}
                            </option>`;
                            });
                        });
                }
                // Change events
                regionSelect.addEventListener('change', function () {
                    resetSelect(distinctSelect, language.selectDistinct);
                    resetSelect(townshipSelect, language.selectTownship);
                    resetSelect(citySelect, language.selectCity);
                    loadDistincts(this.value);
                });

                distinctSelect.addEventListener('change', function () {
                    resetSelect(townshipSelect, language.selectTownship);
                    resetSelect(citySelect, language.selectCity);
                    loadTownships(this.value);
                });

                townshipSelect.addEventListener('change', function () {
                    resetSelect(citySelect, language.selectCity);
                    loadCities(this.value);
                });

                //Restore old values after validation failure
                if (oldRegion) {
                    regionSelect.value = oldRegion;
                    loadDistincts(oldRegion, oldDistinct);
                }

            });
            $(document).ready(function () {
                $('#inputAssignToClass').change(function () {
                    var classId = $(this).val();
                    var url = '{{ route('get.sections.courses.by.classId', 'classId') }}';
                    url = url.replace('classId', classId);
                    $.ajax({
                        url: url,
                        type: 'GET',
                        dataType: 'json',
                        success: function (response) {
                            if (response.sections) {
                                var sectionsDropdown = $('#inputAssignToSection');
                                sectionsDropdown.empty();
                                sectionsDropdown.append($('<option>').text('Section').attr('value',
                                    0))
                                response.sections.forEach(function (section) {
                                    sectionsDropdown.append($('<option>').text(section
                                        .section_name).attr('value', section.id));
                                });
                            }
                        }
                    })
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
                        previewImage.src = '/public/preview.svg';
                    }
                });
               
                flatpickr("#inputBirthday", {
                enableTime: false,
                dateFormat: "d/m/Y",
                defaultDate: "{{ old('birthday') }}",
                maxDate: "today"   // prevent future dates
            });
            
        });
    </script>
    <script>
    const togglePassword = document.querySelector('#togglePassword');
    const password = document.querySelector('#inputPassword4');

    togglePassword.addEventListener('click', function () {
        const type = password.getAttribute('type') === 'password' ? 'text' : 'password';
        password.setAttribute('type', type);

        this.classList.toggle('bi-eye');
        this.classList.toggle('bi-eye-slash');
    });
</script>
@endsection