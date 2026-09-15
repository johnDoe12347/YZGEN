@extends('layouts.app')
@php
    $imagePathPrefix = env('IMAGE_PATH_PREFIX', '');
    $isEnableServer = env('IS_ENABLE_SERVER', false);
    if ($isEnableServer) {
        $teacherProfileImgPath = $imagePathPrefix . '/preview.svg';
    } else {
        $teacherProfileImgPath = '/preview.svg';
    }   
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row pt-4">
                    <div class="d-flex flex-wrap  justify-content-between align-items-center">
                        <p class="ms-3 fw-bold" style="font-size:20px"> @lang('localizationkeys.AddTeacher')</p>
                        <div class="d-flex gap-2 me-3">
                            <button type="button" class=" px-3 btn btn-outline-primary"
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
                    <div class="mb-4">
                        <form class="row mx-2" action="{{ route('teacher.store') }}" method="POST"
                            enctype="multipart/form-data" id="studentForm">
                            @csrf
                            <div class="col-lg-6">
                                <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                    <div class="" style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                        <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                            @lang('localizationkeys.BasicInfo')
                                        </p>
                                    </div>
                                    <div class="col-12 col-md-6  ">
                                        <div class="d-flex flex-column rounded-3 justify-content-center align-items-center"
                                            style="border: 1px dashed #ccc;">
                                            <img id="previewImage" src="{{ asset($teacherProfileImgPath) }}" alt="Preview"
                                                style="max-width: 100%; height: 155px;  padding: 5px;">
                                            <input class="form-control visually-hidden" type="file" id="formFile"
                                                name="photo" accept="image/*">
                                            <label for="formFile"
                                                class="d-flex justify-content-center align-items-center border mb-3 rounded-pill px-3 py-1"
                                                style="cursor: pointer; width: fit-content;">
                                                @lang('localizationkeys.SelectProfile')
                                            </label>
                                        </div>
                                        <div class="row ">
                                            <div class="mb-2">
                                                <label for="inputTeacherLevel"
                                                    class="form-label fw-bold">@lang('localizationkeys.Position')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <select id="inputTeacherLevel" style="font-size: 12px" class="form-select "
                                                    name="teacher_level" required>
                                                    <option value="" disabled selected>
                                                        @lang('localizationkeys.SelectPosition')
                                                    </option>
                                                    <option {{ old('teacher_level') == 'Founder' ? 'selected' : '' }}>
                                                        Founder</option>
                                                    <option {{ old('teacher_level') == 'ကျောင်းအုပ်ကြီး' ? 'selected' : '' }}>
                                                        ကျောင်းအုပ်ကြီး</option>
                                                    <option {{ old('teacher_level') == 'မူလတန်းပြ' ? 'selected' : '' }}>
                                                        မူလတန်းပြ</option>
                                                    <option {{ old('teacher_level') == 'အလယ်တန်း​ပြ' ? 'selected' : '' }}>
                                                        အလယ်တန်း​ပြ</option>
                                                    <option {{ old('teacher_level') == 'အထက်တန်းပြ' ? 'selected' : '' }}>
                                                        အထက်တန်းပြ</option>
                                                    <option {{ old('teacher_level') == 'ကွန်ပြူတာဆရာ' ? 'selected' : '' }}>
                                                        ကွန်ပြူတာဆရာ</option>
                                                    <option {{ old('teacher_level') == 'ကျောင်းဝန်ထမ်း' ? 'selected' : '' }}>
                                                        ကျောင်းဝန်ထမ်း</option>
                                                </select>
                                                @error('teacher_level')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                                @enderror
                                            </div>
                                        </div>
                                        <div>
                                            <label for="inputTeacherLevel"
                                                class="form-label fw-bold">@lang('localizationkeys.JoinedDate')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" class="my-form-control" id="joined_date"
                                                style="font-size: 12px" name="joined_date" required
                                                value="{{ old('joined_date', now()->format('d/m/Y')) }}"
                                                placeholder="dd/mm/yyyy" autocomplete="off">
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
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputFirstName" name="first_name" placeholder="အမည်ထည့်သွင်းရန်"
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
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputLastName" name="last_name" placeholder="type nane in english"
                                                required value="{{ old('last_name') }}">
                                            @error('last_name')
                                                <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col pt-2">
                                            <label for="inputTrc"
                                                class="form-label fw-bold">@lang('localizationkeys.TRCNumber')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control" id="inputTrc"
                                                name="trc" required value="{{ old('trc') }}" placeholder="Teacher TRC">
                                            @error('trc')
                                                <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col pt-2">
                                            <label for="inputState"
                                                class="form-label fw-bold">@lang('localizationkeys.Gender')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <select id="inputState" style="font-size: 12px" style="font-size: 12px"
                                                class="form-select" name="gender" required>
                                                <option value="Male" {{ old('gender') == 'male' ? 'selected' : '' }}>
                                                    @lang('localizationkeys.Male')
                                                </option>
                                                <option value="Female" {{ old('gender') == 'female' ? 'selected' : '' }}>
                                                    @lang('localizationkeys.Female')
                                                </option>
                                            </select>
                                            @error('gender')
                                                <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                </div>
                                            @enderror
                                        </div>
                                        <div class="col pt-2">
                                            <label for="inputState"
                                                class="form-label fw-bold">@lang('localizationkeys.ServiceYear')</label>
                                           <input type="text" class="my-form-control" id="serviceyear" readonly style="font-size: 12px" name="serviceyear">
                                        </div>
                                    </div>
                                </div>
                                {{-- Teacher info --}}
                                <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                    <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                        <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                            @lang('localizationkeys.TeacherInfo')
                                        </p>
                                    </div>
                                    <div class="col-12 col-md-6 py-2">
                                        <label for="inputAddress2"
                                            class="form-label fw-bold">@lang('localizationkeys.NRCNumber')<sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="text" style="font-size: 12px" class="form-control" id="inputZip"
                                            name="nrc" required value="{{ old('nrc') }}" placeholder="12/PaKa(N)123456">
                                        @error('nrc')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                        @enderror
                                    </div>
                                    <div class="col-12 col-md-6 py-2">
                                        <label for="education"
                                            class="form-label fw-bold">@lang('localizationkeys.Education')<sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="text" style="font-size: 12px" class="form-control" id="education"
                                            name="education" placeholder="eg.B.ED" value="{{ old('education') }}">
                                        @error('education')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                        @enderror
                                    </div>
                                    <div class="col-12 col-md-6 py-2">
                                        <label for="inputPhone"
                                            class="form-label fw-bold">@lang('localizationkeys.Phone')<sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="text" style="font-size: 12px" class="form-control" id="inputPhone"
                                            name="phone" placeholder="+959 01......" required value="{{ old('phone') }}">
                                        @error('phone')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                        @enderror
                                    </div>
                                    <div class="col-12 col-md-6 pt-2">
                                        <label for="inputTeacherFees"
                                            class="form-label fw-bold">@lang('localizationkeys.Salary')<sup><i
                                                    class="bi bi-asterisk text-danger"></i></sup></label>
                                        <input type="number" style="font-size: 12px" class="form-control"
                                            id="inputTeacherFees" name="teacher_fees" required
                                            value="{{ old('teacher_fees') }}" placeholder="00000.00">
                                        @error('teacher_fees')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                        @enderror
                                    </div>
                                </div>
                            </div>
                            {{-- right side --}}
                            <div class="col-lg-6">
                                {{-- login info --}}
                                <div class="row g-3 bg-white-10 px-2 py-3 mt-3" style=" border-radius: 10px;font-size: 12px">
                                    <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                        <p style="color: #F79009;font-size:16px;font-weight:bold">
                                            @lang('localizationkeys.LoginInfo')</p>
                                    </div>
                                    <div class="row mb-10 pt-2">
                                        <div class="col ms-3 ">
                                            <label for="inputEmail4"
                                                class="form-label fw-bold">@lang('localizationkeys.UserName')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="text" style="font-size: 12px" class="form-control"
                                                id="inputUserName" name="username" required placeholder="Enter User Name"
                                                value="{{ old('username') }}">
                                            @error('username')
                                                <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                        <div class="col">
                                            <label for="inputPassword4"
                                                class="form-label fw-bold">@lang('localizationkeys.Password')<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <input type="password" style="font-size: 12px" style="font-size: 12px"
                                                class="form-control" id="inputPassword" name="password" required>
                                            @error('password')
                                                <div class="text-danger" style="font-size: 12px;">{{ $message }}</div>
                                            @enderror
                                        </div>
                                    </div>
                                </div>
                                {{-- Address info --}}
                                <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                            <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                                <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                    @lang('localizationkeys.AddressInfo')</p>
                                            </div>
                                            <div class="col-12 col-md-6 pt-2">
                                                <label for="inputAddress"
                                                    class="form-label fw-bold">@lang('localizationkeys.Address')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" style="font-size: 12px" class="form-control"
                                                    id="inputAddress" name="address" placeholder="634 Main St" required
                                                    value="{{ old('address') }}">
                                                @error('address')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-6 pt-2">
                                                <label for="inputNationality"
                                                    class="form-label fw-bold">@lang('localizationkeys.Nationality')<sup><i
                                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                                <input type="text" class="form-control fw-bold"
                                                    style="font-size: 12px" id="inputNationality" name="nationality"
                                                    placeholder="e.g. Myanmar, Thai, ..." required
                                                    value="{{ old('nationality') }}">
                                                @error('nationality')
                                                    <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                                    </div>
                                                @enderror
                                            </div>
                                            <div class="col-12 col-md-6 py-2">
                                                <select class="form-select" id="region_states_id" style="font-size: 12px"
                                                    name="region_states_id" required>
                                                    <option value="" selected disabled>@lang('localizationkeys.SelectRegionStates')
                                                    </option>
                                                    @foreach ($regions as $region)
                                                        <option value="{{ $region->id }}"
                                                            {{ old('region_states_id') == $region->id ? 'selected' : '' }}>
                                                            {{ $region->region_state_name }}
                                                        </option>
                                                    @endforeach
                                                </select>
                                            </div>
                                            <div class="col-12 col-md-6 py-2">
                                                <select class="form-select" id="distinct_id" style="font-size: 12px"
                                                    name="distinct_id" required>
                                                    <option value="" selected disabled>@lang('localizationkeys.SelectDistinct')
                                                </select>
                                            </div>
                                            <div class="col-12 col-md-6 py-2">
                                                <select class="form-select" id="township_id" style="font-size: 12px"
                                                    name="township_id" required>
                                                    <option value="" selected disabled>@lang('localizationkeys.SelectTownship')
                                                </select>
                                            </div>
                                            <div class="col-12 col-md-6 py-2">
                                                <select class="form-select" id="city_id" style="font-size: 12px"
                                                    name="city_id">
                                                    <option value="" selected disabled>@lang('localizationkeys.SelectCity')
                                                </select>
                                            </div>
                                        </div>
                                        {{-- other info --}}
                                        <div class="row g-3 bg-white-10 p-2 mt-3" style=" border-radius: 10px;font-size: 12px">
                                        <div style="border-bottom: 1px solid #e5e4e4; width: 100%;">
                                            <p style="color: #00A5BD;font-size:16px;font-weight:bold">
                                                @lang('localizationkeys.OtherInfo')</p>
                                        </div>
                                        <div class=" col-12 col-md-6 py-2">
                                            <label for="role" class="pb-2">Role<sup><i
                                                        class="bi bi-asterisk text-danger"></i></sup></label>
                                            <select class="form-select" id="role" style="font-size: 12px" name="role"
                                                required>
                                                <option value="" selected disabled>--</option>
                                                @foreach ($roles as $role)
                                                <option value="{{ $role->name }}" {{ old('role')==$role->name ? 'selected' :
                                                    '' }}>
                                                    {{ $role->name }}
                                                </option>
                                                @endforeach
                                            </select>
                                            @error('role')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                            @enderror
                                        </div>
                                        <div class=" col-12 col-md-6 py-2">
                                            <label for="inputRemarks"
                                                class="form-label">@lang('localizationkeys.Remarks')</label>
                                            <textarea style="font-size: 12px" class="form-control fw-bold" id="remarks"
                                                name="remarks" required
                                                placeholder="any notes or remarks">{{ old('remarks') }}</textarea>
                                            @error('remarks')
                                            <div class="text-danger" style="font-size: 12px;">{{ $message }}
                                            </div>
                                            @enderror
                                        </div>
                                    </div>
                            </div>

                        </form>
                    </div>
                    @include('layouts.footer')
                </div>
            </div>
        </div>
        <script>
            $(function () {
                // Initialize Flatpickr
                flatpickr("#joined_date", {
                    enableTime: false,
                    dateFormat: "d/m/Y",
                    maxDate: "today",
                    onChange: function () {
                        calculateServiceYear();
                    }
                });
                // Also handle manual typing
                $('#joined_date').on('change', function () {
                    calculateServiceYear();
                });
                function calculateServiceYear() {
                    const val = $('#joined_date').val().trim();
                    if (!val) {
                        $('#serviceyear').val('');
                        return;
                    }
                    const parts = val.split('/');
                    if (parts.length !== 3) {
                        $('#serviceyear').val('');
                        return;
                    }
                    const day = parseInt(parts[0], 10);
                    const month = parseInt(parts[1], 10) - 1; // JS month index
                    const year = parseInt(parts[2], 10);

                    const joinedDate = new Date(year, month, day);
                    const today = new Date();

                    if (isNaN(joinedDate.getTime())) {
                        $('#serviceyear').val('');
                        return;
                    }
                    let years = today.getFullYear() - joinedDate.getFullYear();
                    let months = today.getMonth() - joinedDate.getMonth();

                    // Adjust month if day not reached yet
                    if (today.getDate() < joinedDate.getDate()) {
                        months--;
                    }
                    // Normalize negative months
                    if (months < 0) {
                        years--;
                        months += 12;
                    }
                    // Prevent negative values
                    if (years < 0) {
                        $('#serviceyear').val('');
                        return;
                    }
                    $('#serviceyear').val(
                        `${years} @lang('localizationkeys.Year') ${months} @lang('localizationkeys.Month')`
                    );
                }
                // Calculate on page load if value already exists
                if ($('#joined_date').val()) {
                    calculateServiceYear();
                }
            });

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
            });
        </script>
@endsection